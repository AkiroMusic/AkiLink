using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using AkiLink.Services;
using AkiLink.ViewModels;

namespace AkiLink;

public partial class App : Application
{
    private ServiceProvider? _serviceProvider;
    private IBluetoothAudioService? _btService;
    private IAudioVolumeService? _volumeService;
    private ISettingsService? _settingsService;
    private MainViewModel? _viewModel;
    private SystemTrayService? _trayService;

    // Held for the entire process lifetime so a second launched instance can
    // detect us. The OS releases the kernel handle when the process exits, so
    // there is no leak even though we never dispose it explicitly.
    private Mutex? _singleInstanceMutex;

    // Named event used to ask the running instance to restore its main window.
    // It is independent of the executable name, so a renamed exe (including
    // the versioned release artifacts) still activates the existing instance.
    private EventWaitHandle? _activateEvent;
    private EventWaitHandle? _shutdownEvent;
    private Thread? _activateListener;

    private const string SingleInstanceMutexName = "AkiLink_SingleInstance_v1";
    private const string ActivateEventName = "AkiLink_Activate_v1";

    public App()
    {
        DispatcherUnhandledException += OnDispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += OnAppDomainUnhandledException;
        TaskScheduler.UnobservedTaskException += OnTaskUnobservedException;
    }

    /// <summary>
    /// Signals the existing AkiLink instance (if any) to restore and focus its
    /// main window. Prefers the named activation event; falls back to locating a
    /// window titled "AkiLink" owned by a process with our own process name.
    /// Best-effort: if activation fails the duplicate instance still exits.
    /// </summary>
    private static void ActivateExistingInstance()
    {
        try
        {
            using var existing = EventWaitHandle.OpenExisting(ActivateEventName);
            existing.Set();
            return;
        }
        catch
        {
            // No running instance with the event (or access denied) — fall back below.
        }

        try
        {
            var processName = System.Diagnostics.Process.GetCurrentProcess().ProcessName;
            foreach (var process in System.Diagnostics.Process.GetProcessesByName(processName))
            {
                var handle = FindMainWindow(process.Id);
                if (handle == IntPtr.Zero) continue;

                NativeMethods.ShowWindow(handle, NativeMethods.SW_RESTORE);
                NativeMethods.SetForegroundWindow(handle);
                break;
            }
        }
        catch
        {
            // Best-effort activation — if this fails the duplicate instance still exits.
        }
    }

    private static IntPtr FindMainWindow(int processId)
    {
        IntPtr found = IntPtr.Zero;
        NativeMethods.EnumWindows((hwnd, _) =>
        {
            NativeMethods.GetWindowThreadProcessId(hwnd, out var owner);
            if (owner != processId) return true;

            var title = new StringBuilder(64);
            NativeMethods.GetWindowText(hwnd, title, title.Capacity);
            if (!string.Equals(title.ToString(), "AkiLink", StringComparison.Ordinal)) return true;

            found = hwnd;
            return false;
        }, IntPtr.Zero);
        return found;
    }

    private void StartActivateListener()
    {
        try
        {
            _activateEvent = new EventWaitHandle(false, EventResetMode.AutoReset, ActivateEventName);
            _shutdownEvent = new EventWaitHandle(false, EventResetMode.ManualReset);
            var handles = new WaitHandle[] { _activateEvent, _shutdownEvent };

            _activateListener = new Thread(() =>
            {
                while (true)
                {
                    try
                    {
                        var signaled = WaitHandle.WaitAny(handles);
                        if (signaled == 1) return; // shutdown requested
                        if (signaled == 0)
                        {
                            Dispatcher.BeginInvoke(() => _trayService?.ShowWindow());
                        }
                    }
                    catch
                    {
                        return; // handles disposed during shutdown
                    }
                }
            })
            {
                IsBackground = true,
                Name = "AkiLink activation listener"
            };
            _activateListener.Start();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[AkiLink] Failed to create activation listener: {ex.Message}");
        }
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // ─── Single-instance guard ────────────────────────────────────────
        // A named Mutex is held for the lifetime of the process (stored in a
        // field, NOT disposed here — `using` would release it as soon as
        // OnStartup returns and defeat the whole guard). When a second instance
        // starts and cannot acquire it, we signal the existing window to restore
        // and exit immediately — no second process, no second tray icon, no
        // conflicting AudioPlaybackConnection on the same adapter.
        var createdNew = true;
        try
        {
            _singleInstanceMutex = new Mutex(true, SingleInstanceMutexName, out createdNew);
        }
        catch (Exception ex)
        {
            // If the named mutex cannot be created (restricted environment),
            // keep starting instead of failing the whole app.
            System.Diagnostics.Debug.WriteLine($"[AkiLink] Single-instance mutex failed: {ex.Message}");
        }

        if (!createdNew)
        {
            ActivateExistingInstance();
            Shutdown();
            return;
        }
        // ──────────────────────────────────────────────────────────────────

        try
        {
            // Initialize localization (loads en-US by default)
            _ = LocalizationService.Instance;

            // Build DI container
            var services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();

            // Resolve services from DI
            _volumeService = _serviceProvider.GetRequiredService<IAudioVolumeService>();
            _btService = _serviceProvider.GetRequiredService<IBluetoothAudioService>();
            _settingsService = _serviceProvider.GetRequiredService<ISettingsService>();

            _viewModel = _serviceProvider.GetRequiredService<MainViewModel>();

            // Create main window
            var mainWindow = new MainWindow
            {
                DataContext = _viewModel
            };

            // System tray
            _trayService = new SystemTrayService(
                mainWindow,
                _serviceProvider.GetService<ILogger<SystemTrayService>>());
            _trayService.Initialize();

            // Surface background connection events (connected / unexpected drop)
            // as tray balloon notifications. Attached here, not via DI, because
            // the tray service needs the Window which needs this ViewModel.
            _viewModel.AttachNotificationService(_trayService);

            mainWindow.Show();

            // Listen for a second instance asking us to restore the window.
            StartActivateListener();

            // Auto-connect to the last device on startup (if enabled).
            // Fire-and-forget: TryAutoConnectAsync is best-effort and swallows
            // its own exceptions, so a stale/offline device can't break startup.
            _ = _viewModel.TryAutoConnectAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[AkiLink] Startup failed: {ex}");

            var fullMessage = ex.Message;
            if (ex.InnerException != null)
            {
                fullMessage += $"\n\n── Inner Exception ──\n{ex.InnerException.Message}";
                if (ex.InnerException.InnerException != null)
                    fullMessage += $"\n\n── Inner Inner Exception ──\n{ex.InnerException.InnerException.Message}";
            }

            var title = LocalizationService.GetString("StartupErrorTitle");
            var body = LocalizationService.GetString("StartupErrorMessage", fullMessage);
            MessageBox.Show(
                body,
                title,
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown();
        }
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddLogging(builder =>
        {
            builder.AddDebug();
            builder.SetMinimumLevel(LogLevel.Information);
        });

        services.AddSingleton<IBluetoothPlatform, WinRtBluetoothPlatform>();
        services.AddSingleton<IBluetoothAudioService, BluetoothAudioService>();
        services.AddSingleton<IAudioVolumeService, AudioVolumeService>();
        services.AddSingleton<ISettingsService, SettingsService>();
        services.AddSingleton<IAutoStartService, RegistryAutoStartService>();
        services.AddTransient<MainViewModel>();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        // Stop the activation listener before tearing services down.
        try
        {
            _shutdownEvent?.Set();
            _activateListener?.Join(TimeSpan.FromMilliseconds(500));
        }
        catch { /* best-effort during shutdown */ }

        // Save any pending settings before teardown
        _viewModel?.SaveSettings();

        _trayService?.Dispose();
        _viewModel?.Dispose();
        (_btService as IDisposable)?.Dispose();
        (_settingsService as IDisposable)?.Dispose();
        _serviceProvider?.Dispose();

        _activateEvent?.Dispose();
        _shutdownEvent?.Dispose();
        _singleInstanceMutex?.Dispose();
        base.OnExit(e);
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        var logger = _serviceProvider?.GetService<ILogger<App>>();
        if (logger is not null)
            logger.LogError(e.Exception, "Dispatcher exception");
        else
            System.Diagnostics.Debug.WriteLine($"[AkiLink] Dispatcher exception: {e.Exception}");
        e.Handled = true;
    }

    private void OnAppDomainUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        var logger = _serviceProvider?.GetService<ILogger<App>>();
        if (logger is not null)
            logger.LogError("AppDomain unhandled: {ExceptionObject}", e.ExceptionObject);
        else
            System.Diagnostics.Debug.WriteLine($"[AkiLink] AppDomain unhandled: {e.ExceptionObject}");
    }

    private void OnTaskUnobservedException(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        var logger = _serviceProvider?.GetService<ILogger<App>>();
        if (logger is not null)
            logger.LogError(e.Exception?.InnerException, "Task unobserved exception");
        else
            System.Diagnostics.Debug.WriteLine($"[AkiLink] Task unobserved exception: {e.Exception?.InnerException}");
        e.SetObserved();
    }
}

/// <summary>
/// Win32 interop helpers used for single-instance window activation.
/// </summary>
internal static class NativeMethods
{
    /// <summary>Restores a minimized window and brings it to the foreground.</summary>
    [DllImport("user32.dll")]
    public static extern bool SetForegroundWindow(IntPtr hWnd);

    /// <summary>Shows a window using the specified command (SW_RESTORE / SW_SHOW).</summary>
    [DllImport("user32.dll")]
    public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    /// <summary>Enumerates top-level windows.</summary>
    [DllImport("user32.dll")]
    public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

    /// <summary>Gets the process id owning a window handle.</summary>
    [DllImport("user32.dll")]
    public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out int processId);

    /// <summary>Reads the window title text.</summary>
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

    public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    public const int SW_RESTORE = 9;
}
