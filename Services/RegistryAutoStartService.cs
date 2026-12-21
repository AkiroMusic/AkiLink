using Microsoft.Win32;

namespace AkiLink.Services;

/// <summary>
/// Writes the HKCU Run key — the standard per-user auto-start location.
/// No elevation is required and the entry survives until the user removes it.
/// </summary>
public sealed class RegistryAutoStartService : IAutoStartService
{
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "AkiLink";

    public void SetEnabled(bool enabled)
    {
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(RunKeyPath);
            if (key is null) return;

            if (enabled)
            {
                // Quote the executable path — it can contain spaces. Environment.ProcessPath
                // returns the actual running exe (also correct for single-file publish).
                var exePath = Environment.ProcessPath;
                if (!string.IsNullOrWhiteSpace(exePath))
                {
                    key.SetValue(ValueName, $"\"{exePath}\"");
                }
            }
            else
            {
                key.DeleteValue(ValueName, throwOnMissingValue: false);
            }
        }
        catch (Exception ex)
        {
            // Registry access failure (e.g. policy-restricted environment) must
            // never crash the app — the setting simply won't apply this time.
            System.Diagnostics.Debug.WriteLine($"[AkiLink] Failed to update auto-start registry: {ex.Message}");
        }
    }
}
