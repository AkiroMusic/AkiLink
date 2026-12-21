# AkiLink — Bluetooth Audio Receiver for Windows

[![Website](https://img.shields.io/badge/site-akiromusic.github.io-6D82FF)](https://akiromusic.github.io/AkiLink/)
[![Release](https://img.shields.io/github/v/release/AkiroMusic/AkiLink?style=flat-square&label=Latest%20Release&color=6C8CFF)](https://github.com/AkiroMusic/AkiLink/releases/latest)
[![Tests](https://img.shields.io/badge/tests-83%20passed-22c55e?style=flat-square)](https://github.com/AkiroMusic/AkiLink/tree/main/tests/AkiLink.Tests)
[![License](https://img.shields.io/badge/license-MIT-6C8CFF?style=flat-square)](LICENSE)

**AkiLink** is a modern WPF desktop application that turns your Windows PC into a high-quality Bluetooth audio receiver. It uses the WinRT `AudioPlaybackConnection` API to receive streaming audio from paired Bluetooth devices (phones, tablets, etc.) with low latency and minimal setup.

> **Maintenance status:** AkiLink is feature-complete and no longer maintained. No further updates are planned, and issues/pull requests are not guaranteed a response. The repository and all releases stay online for download and forking under the MIT license.
>
> **v1.2.2 — Final maintenance release**
> Fixes a set of audit findings from v1.2.1: Start with Windows no longer touches the registry while loading settings; auto-reconnect no longer leaves Connect disabled after a drop; CoreAudio COM vtable layouts match the Windows SDK headers; single-instance activation works for renamed executables and hidden-to-tray windows; the selected-device panel shows again; device refreshes keep the selection and connected state; localization keys are complete and refresh at runtime; dead history/compact-mode code and unused styles were removed. See the [Version History](#version-history) for details.

## Download

| Platform | Package | Notes |
|----------|---------|-------|
| Windows 10/11 x64 | [AkiLink-v1.2.2-win-x64-setup.exe](https://github.com/AkiroMusic/AkiLink/releases/latest/download/AkiLink-v1.2.2-win-x64-setup.exe) | **Recommended** — Inno Setup installer (requires .NET 10 Desktop Runtime) |
| Windows 10/11 x64 | [AkiLink-v1.2.2-win-x64-self-contained.exe](https://github.com/AkiroMusic/AkiLink/releases/latest/download/AkiLink-v1.2.2-win-x64-self-contained.exe) | Single file, no runtime required, larger file |
| Windows 10/11 x64 | [AkiLink-v1.2.2-win-x64-self-contained.zip](https://github.com/AkiroMusic/AkiLink/releases/latest/download/AkiLink-v1.2.2-win-x64-self-contained.zip) | Portable — unpack and run, no runtime required |
| Windows 10/11 x64 | [AkiLink-v1.2.2-win-x64-framework-dependent.exe](https://github.com/AkiroMusic/AkiLink/releases/latest/download/AkiLink-v1.2.2-win-x64-framework-dependent.exe) | Single file, requires .NET 10 Desktop Runtime |

---

## Features

- **Device Discovery** — Scan for paired Bluetooth audio devices using `AudioPlaybackConnection.GetDeviceSelector()`
- **One-Click Connect / Disconnect** — Establish or tear down audio connections with a single click
- **Real-Time Status** — Monitor connection state changes (connected / disconnected / error) as they happen
- **System Tray Support** — Minimize to tray on close; audio continues in the background; left-click restores the window
- **Volume Control** — Master volume slider + mute toggle, synced to Windows system audio
- **Audio Codec Preferences** — Preferred codec (Auto / SBC / AAC / aptX / LDAC), bitrate, sample rate (44100 / 48000 Hz) and transmission mode (Balanced / Best Quality / Low Latency). Actual negotiation is done by Windows and the connected device; these are preferences and display labels, not a forced codec.
- **Auto-Reconnect** — Automatically reconnects when the paired device comes back in range
- **Auto-Connect on Startup** — Optionally reconnects to the last used device when AkiLink starts
- **Start with Windows** — Optional auto-launch at sign-in (user-level registry entry, toggle in Settings)
- **Background Notifications** — Tray balloon alerts on connect and unexpected disconnect (suppressed for user-initiated disconnects)
- **Localization** — English and Chinese (中文) UI languages, switchable at runtime
- **Dark Theme** — Modern dark UI with card-style layout throughout

## Architecture

```
AkiLink/
├── Converters/          # XAML value converters
│   ├── BoolToBrushConverter.cs
│   ├── BoolToVisibilityConverter.cs
│   ├── ConnectionStateToColorConverter.cs
│   ├── InverseBoolConverter.cs
│   ├── ViewToActiveBackgroundConverter.cs
│   ├── ViewToActiveBrushConverter.cs
│   └── ViewTypeToVisibilityConverter.cs
├── Controls/
│   └── CardBorder.cs                # Card frame with recessed inner hairline
├── Models/              # Data models and enums
│   ├── AppSettings.cs
│   ├── AudioCodecSettings.cs
│   ├── BluetoothDeviceInfo.cs
│   └── ConnectionQuality.cs
├── Resources/           # Icons, fonts and locale strings
│   ├── AkiLink.ico                  # App icon (multi-size 16/24/32/48/64/128/256)
│   ├── AkiLink.png                  # Source PNG (1254×1254, transparent background)
│   ├── Fonts/                       # 9 embedded static TTFs (Plus Jakarta Sans, Fraunces, IBM Plex Mono)
│   ├── Locale.en-US.xaml
│   └── Locale.zh-CN.xaml
├── Services/            # Core business logic
│   ├── AudioVolumeService.cs        # Windows CoreAudio COM wrapper
│   ├── BluetoothAudioService.cs     # WinRT AudioPlaybackConnection
│   ├── IAudioVolumeService.cs
│   ├── IAutoStartService.cs         # Auto-start registry abstraction
│   ├── IBluetoothAudioService.cs
│   ├── IBluetoothPlatform.cs        # WinRT platform abstraction for tests
│   ├── INotificationService.cs      # Desktop notification abstraction
│   ├── ISettingsService.cs
│   ├── LocalizationService.cs       # Runtime language switching
│   ├── RegistryAutoStartService.cs  # HKCU Run key implementation
│   ├── SettingsService.cs           # Coalesced JSON persistence
│   ├── SystemTrayService.cs         # System tray icon + notifications
│   └── WinRtBluetoothPlatform.cs
├── Styles/              # XAML resources and control templates
│   ├── Brushes.xaml                 # Color palette (dark + light definitions)
│   ├── Controls.xaml                # All control styles
│   └── ModernTheme.xaml             # Theme entry point
├── ViewModels/          # MVVM view models
│   └── MainViewModel.cs
├── Views/               # XAML user controls
│   ├── SettingsPanel.xaml
│   └── SettingsPanel.xaml.cs
├── docs/                # GitHub Pages landing site
│   ├── .nojekyll
│   ├── index.html
│   └── assets/                      # palette.css, style.css, tokens.css
├── scripts/
│   └── package.ps1                  # Reproducible build of the four release assets
├── tests/               # Unit tests (xUnit + Moq)
│   └── AkiLink.Tests/
│       ├── AkiLink.Tests.csproj
│       ├── AudioVolumeServiceComLayoutTests.cs   # 7 tests
│       ├── IconGeometriesTests.cs                # 7 tests
│       ├── MainViewModelTests.cs                 # 63 tests
│       └── SettingsServiceTests.cs               # 6 tests
├── AkiLink.csproj       # Project file (net10.0-windows10.0.19041.0)
├── AkiLink-setup.iss    # Inno Setup installer script
├── App.xaml             # Application entry + resources
├── App.xaml.cs          # Startup / shutdown / single-instance orchestration
├── IconGeometries.cs    # SVG path data for sidebar icons
├── MainWindow.xaml      # Main window layout
├── MainWindow.xaml.cs   # Window lifecycle + minimize-to-tray
├── app.manifest         # DPI awareness (PerMonitorV2)
├── global.json          # .NET SDK pinning (10.0.301, latestPatch)
├── Directory.Build.props
├── LICENSE
├── README.md
└── .gitignore
```

## Requirements

- **Windows 10** (build 19041+) or **Windows 11**
- **.NET 10 SDK** — `global.json` pins `10.0.301` with `rollForward: latestPatch`, so later 10.0.3xx patch releases work
- Bluetooth adapter supporting audio playback connections

## Getting Started

```bash
# Build
dotnet build

# Run
dotnet run

# Test
dotnet test ./tests/AkiLink.Tests/AkiLink.Tests.csproj
```

The app uses `net10.0-windows10.0.19041.0` to access WinRT APIs (`Windows.Devices.Enumeration`, `Windows.Media.Audio`).

## Build & Packaging

The four release assets are produced by one script:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/package.ps1
```

It reads the version from `AkiLink.csproj` and writes, into `release/`:

| Artifact | How it is built |
|----------|-----------------|
| `AkiLink-v<version>-win-x64-framework-dependent.exe` | `dotnet publish -r win-x64 --self-contained false -p:PublishSingleFile=true` |
| `AkiLink-v<version>-win-x64-self-contained.exe` | `dotnet publish -r win-x64 --self-contained true -p:PublishSingleFile=true` |
| `AkiLink-v<version>-win-x64-self-contained.zip` | non-single-file self-contained publish, zipped |
| `AkiLink-v<version>-win-x64-setup.exe` | non-single-file framework-dependent publish + Inno Setup 6 (`ISCC.exe`) |
| `SHA256SUMS-v<version>.txt` | SHA-256 hashes of the four artifacts |

Requirements: .NET 10 SDK, Inno Setup 6 (`ISCC.exe` on PATH or under `%LOCALAPPDATA%\Programs\Inno Setup 6\`). Pass `-IsccPath <path>` for a custom install, and `-KeepStaging` to keep the staging folders. The script runs under Windows PowerShell 5.1 and PowerShell 7.

## Testing

83 unit tests covering:

- Constructor initialization and service subscription
- Device scanning states (success, failure, empty results)
- Device snapshot refresh (selection and connected flag preserved, connected device retained)
- Connection lifecycle (connect, disconnect, auto-reconnect; Connect does not hang with auto-reconnect enabled)
- Per-device connection state (connected flag set/cleared on the device that actually holds the connection)
- Selected-device state (`HasSelectedDevice` notification)
- Volume and mute synchronization (guard against infinite loops)
- Settings persistence (loads saved non-default settings without clobbering them at startup)
- Mute/volume changes persist to settings (toggle mute, external volume/mute changes)
- Settings coalesced file persistence (background flush, atomic write, corrupt-file fallback)
- Start with Windows (loading never touches the registry; toggling calls the auto-start service via `IAutoStartService`)
- Localization (key parity between locales, runtime `LanguageChanged` notification without a WPF Application, unsubscribe on dispose)
- CoreAudio COM interface layouts (GUIDs, vtable method order and key signatures match the Windows SDK headers)
- Codec settings propagation
- `CanExecute` logic for connect/disconnect buttons
- Auto-connect on startup (guard flags, device matching, LastDeviceId persistence)
- Background notifications on connect/disconnect (and suppression for user-initiated disconnects)
- Icon geometry parsing

Run with:

```bash
dotnet test ./tests/AkiLink.Tests/AkiLink.Tests.csproj
```

## Version History

- **v1.2.2** — Final maintenance release (83 tests). **Fixes:** (1) `Start with Windows` no longer writes or deletes the HKCU Run entry when settings are loaded — registry access moved behind `IAutoStartService` and only runs when the user flips the toggle; (2) with Auto-Reconnect enabled, `Connect` awaited the never-ending reconnect loop and left the Connect button disabled forever after a drop — the loop now starts fire-and-forget; (3) `IMMDeviceEnumerator`, `IMMNotificationClient` and `IAudioEndpointVolume` COM declarations corrected to match `mmdeviceapi.h` / `endpointvolume.h` (added `GetDevice`, `VolumeStepUp/Down`, `GetVolumeStepInfo`; removed the nonexistent `SetVolumeStep` and `OnQueryRemove`), guarded by reflection tests; (4) failed or cancelled connections are now disposed on an MTA background thread through `TrackDispose`, like every other teardown; (5) the selected-device info block (Device/Status) now shows — it was bound to an object with a bool converter and could never become visible; (6) scanning/refresh no longer drops the selected device or its connected state; (7) duplicate-instance activation uses a named `AkiLink_Activate_v1` event plus a window-title fallback, so it works for hidden-to-tray windows and renamed executables (such as `AkiLink-v1.2.2-win-x64-self-contained.exe`); (8) tray menu/tooltip, window button tooltips, startup error dialog, device counts, bitrate/sample-rate labels, codec descriptions and quality labels (`~80 ms (est.)`, `—`, `Auto`) are localized and refresh on language change; (9) removed the unreachable connection-history panel, `IDialogService`, `CompactNoDevice` leftovers and unused converters/styles/brushes; (10) added `scripts/package.ps1` to build all four release assets reproducibly. **Cleanup:** the connection-history panel and `IDialogService` (already removed from the UI in v1.1) are deleted, as are `ViewTypeEqualityConverter`, `BoolToOpacityConverter` and `PercentToSignalOpacityConverter`.
- **v1.2.1** — New **Start with Windows** option: a toggle in Settings registers AkiLink in the per-user `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` key (quoted executable path via `Environment.ProcessPath`, which also works for single-file publish) so the app launches automatically at sign-in. Toggling off removes the registry entry; registry failures are caught and logged, never crashing the app. **Known defect, fixed in v1.2.2:** loading settings also wrote/deleted the Run entry unconditionally, which could clobber a manual override or register a test host. 1 new unit test (75 total at the time).
- **v1.2.0** — Removed the live VU meter feature: `AudioLevelMeterService`, `IAudioLevelMeterService`, and `PercentToGridLengthConverter` were deleted (the meter polled CoreAudio `IAudioMeterInformation` at 33 Hz for the app's entire lifetime, needlessly waking the CPU even when idle in the tray — the biggest background-resource consumer). The LEVEL card was removed from the Devices view, the `LevelTitle` locale keys were dropped, and the 6 meter tests were removed (80 → 74 tests). Also: tray icon left-click now shows/restores the window (previously only the context menu or balloon-click did). Plus 9 robustness fixes from the stability audit: **(1)** connect is now guarded by a `SemaphoreSlim` gate and a VM-level `IsConnecting` flag so double-clicks can never launch two overlapping `AudioPlaybackConnection`s; **(2)** `Disconnect()` cancels an in-flight connect instead of racing it; **(3)** the auto-reconnect loop shares the same connect gate, eliminating the manual-vs-auto reconnect race that caused Bluetooth reconnect loops; **(4)** `AudioVolumeService` now implements `IMMNotificationClient` and re-binds the volume endpoint when the OS default playback device changes (headphones plugged in, output switched) without restarting the app; **(5)** `SettingsService.Dispose` now does a bounded wait for the in-flight flush (plus `_disposed` guards in `Save`/`FlushLoopAsync`) so the final settings write can never be lost or hung at exit; **(6)** `Connect()` captures the target device up front so selection changes mid-await can't corrupt the connected-device bookkeeping; **(7)** `FireOnUiThread` no longer runs mutated observable state inline off the UI thread during shutdown — it logs and drops instead; **(8)** `T()` tolerates stray `{` in external error strings (no more `FormatException` losing status updates); **(9)** volume/mute events fire only when the value actually changed (no duplicate notification storms).
- **v1.1.8** — Three new features: **auto-connect on startup** (a new `AutoConnectOnStartup` toggle in Settings persists `LastDeviceId` after every successful connect, and `TryAutoConnectAsync` — fired after the main window shows — scans, merges into the `Devices` collection, matches on the saved device ID, and connects; best-effort and silently tolerant of failure); **background notifications** (a new `INotificationService` abstraction implemented by `SystemTrayService.ShowBalloonTip`, raising a tray balloon on connect and on unexpected disconnect, while a `_userInitiatedDisconnect` flag suppresses the disconnect toast when the user disconnects deliberately); and a live VU level meter (removed in v1.2.0). 15 new unit tests (80 total at the time).
- **v1.1.7** — "Ethereal Glass" redesign: the UI now follows the Aki Design System — Plus Jakarta Sans for UI text, Fraunces (serif) for card titles, IBM Plex Mono for numeric values (9 static TTFs embedded via pack URIs, name tables repaired so the family loads reliably); a new dark palette (`#0E1016` background, `#171A23` / `#212531` surfaces, `#6C8CFF` accent, `#A78BFA` secondary); cards are 24px-radius with 24px padding, a hairline border plus a recessed 5px inner hairline drawn by the new `CardBorder` control (double-frame look); the sidebar became a Material 3 navigation rail (80px wide, 52px buttons, radius 14, 21px icons, 10px labels) with an accent-tinted active pill; a 40px frosted-glass title bar and a 28px glass status bar; two ambient radial glow gradients (accent top-left, accent-secondary bottom-right) replace the old static star field; and the volume percentage now renders in IBM Plex Mono per the numeric-value rule.
- **v1.1.6** — New app icon with a transparent background: the icon is now a 1254×1254 ARGB PNG and the `.ico` was rebuilt as a proper multi-size set (16/24/32/48/64/128/256) instead of the previous single 16×16 frame, so the exe, taskbar, and system-tray icons render crisply at every DPI. The title-bar icon now also benefits from the alpha channel.
- **v1.1.5** — Single-instance guard + UI polish: a named Mutex held for the process lifetime enforces one running instance — launching a second instance restores + foregrounds the existing window and exits, eliminating duplicate processes, duplicate tray icons, and conflicting `AudioPlaybackConnection`s on the same adapter; the header bar (app title + connection status) was removed for a more compact layout; the decorative star background lost its animation (the entire `<Window.Triggers>` storyboard and per-star scale transforms were deleted) and the 8 stars now sit static in the bottom-right at 0.12 opacity; the device list shows a per-device "connected" status row (green dot + label + realtime codec), tracked via a dedicated `_connectedDevice` field so the flag clears correctly even when the selection changes between connect and disconnect (4 new tests); the Quality Guide card was redesigned as a flat informational panel with a left accent rail and a TIP badge (new `QualityGuideBadge` key, EN + ZH); scrollbars were slimmed (6px → 3px, thumb 24px → 12px) and the settings list no longer stretches its content horizontally.
- **v1.1.4** — Fix 10 audit findings: tray "Quit" no longer leaves a zombie window (real exit via `AllowClose` gate); mute toggles and external volume/mute changes now persist to settings; settings writes are coalesced onto a background thread with atomic file replacement (no more per-slider-delta synchronous disk I/O on the UI thread) plus a synchronous flush on exit; maximize now respects the secondary monitor's work area; CoreAudio COM objects are released on every init failure path (no RCW leaks); `BluetoothAudioService` gained a disposed guard, a defensive try/catch in the state handler, and a bounded dispose-wait timeout; the Win11 compatibility GUID is documented (Windows 11 shares the Windows 10 GUID). Also wired `IDialogService` into DI and added 15 new unit tests (48 MainViewModel + 6 SettingsService) for the persistence and coalescing behavior.
- **v1.1.3** — Fix volume slider fighting user input: CoreAudio callbacks now filter out the app's own volume/mute changes via a dedicated `AppEventContext` GUID (dragging the slider is no longer echoed back and snapped); the slider also gets explicit `SmallChange="0.01"` / `LargeChange="0.1"` — WPF defaults both to `1.0`, which with `Maximum=1` made one track click jump straight to 0% or 100%. Track hit-area enlarged 4px → 32px, and the track background is now declared before the Track so the 4px bar renders behind the 16px thumb circle instead of crossing through it. Verified with a COM-level probe, an end-to-end event harness, and a WPF command probe (track click ±10%, keyboard ±1%, zero echo-back).
- **v1.1.2** — Fix Bluetooth reconnect loops and device corruption: serialized connection teardown (`TrackDispose` / `WaitForPendingDisposeAsync`) so a new `AudioPlaybackConnection` is never created while the previous one is still alive; bounded blocking teardown on shutdown to prevent half-open A2DP links; exponential backoff (5s → 60s cap) in the auto-reconnect loop to avoid the known Windows 11 fastfail from repeated `StartAsync` calls. Verified on real hardware with 10 connect/disconnect cycles — device name integrity preserved, clean shutdown, zero errors in the Windows event log.
- **v1.1.1** — Fix settings clobbering at startup (partial defaults like `Volume=0` / `Language=en-US` were persisted over saved values) and fix the crash when launching with `isMuted:true`: `IAudioEndpointVolume` reordered to native vtable order, and all CoreAudio COM interfaces now use `[ComImport]` + `[InterfaceType(InterfaceIsIUnknown)]` + `[PreserveSig]` so the CCW callback vtable is built from interface declaration order (fixes native access violations in `audioses.dll` after `OnNotify`, see dotnet/runtime#127512).
- **v1.1** — 3-tab sidebar layout, DI container, settings persistence, custom title bar. Removed the compact-mode overlay and connection-history panel from the UI.
- **v1.0** — Initial release.

> Tags `v1.1`–`v1.1.3` have no prebuilt binaries; their GitHub Releases carry build notes only, and the source can be built from each tag. Prebuilt assets start at `v1.1.4`.

## Tech Stack

| Layer | Technology |
|-------|-----------|
| UI Framework | WPF (.NET 10) |
| Architecture | MVVM (CommunityToolkit.Mvvm) |
| Bluetooth API | WinRT `AudioPlaybackConnection` |
| Audio Volume | Windows CoreAudio COM (IMMDeviceEnumerator) |
| System Tray | Hardcodet.NotifyIcon.Wpf |
| Testing | xUnit + Moq |
| Packaging | dotnet publish + Inno Setup 6 |
| Icon Tools | PowerShell System.Drawing (PNG → multi-size ICO) |

## License

MIT — see [LICENSE](LICENSE).

---

*Crafted with discipline. ulw*

---

# AkiLink — 蓝牙音频接收器

[![网站](https://img.shields.io/badge/site-akiromusic.github.io-6D82FF)](https://akiromusic.github.io/AkiLink/)
[![Release](https://img.shields.io/github/v/release/AkiroMusic/AkiLink?style=flat-square&label=Latest%20Release&color=6C8CFF)](https://github.com/AkiroMusic/AkiLink/releases/latest)
[![Tests](https://img.shields.io/badge/tests-83%20passed-22c55e?style=flat-square)](https://github.com/AkiroMusic/AkiLink/tree/main/tests/AkiLink.Tests)
[![License](https://img.shields.io/badge/license-MIT-6C8CFF?style=flat-square)](LICENSE)

**AkiLink** 是一款现代化的 WPF 桌面应用，可以将你的 Windows 电脑变成高品质蓝牙音频接收器。它通过 WinRT `AudioPlaybackConnection` API 接收来自已配对蓝牙设备（手机、平板等）的流式音频，延迟低、设置简单。

> **维护状态：** AkiLink 已功能完备并停止维护，不再规划更新，Issue / PR 不保证回复。仓库与全部 Release 会继续保留，可自由下载、复刻（fork），遵循 MIT 许可。
>
> **v1.2.2 — 最终维护版**
> 修复 v1.2.1 的审计问题：加载设置不再改动开机自启注册表；开启自动重连后掉线不会再把连接按钮永久锁死；CoreAudio COM 接口布局与 Windows SDK 头文件一致；单实例激活支持改名 exe 与隐藏到托盘的窗口；已选设备信息区重新显示；设备刷新保留选中与已连接状态；本地化键补齐并支持运行时刷新；清理历史面板与精简模式遗留的死代码、死样式。详见[版本历史](#版本历史)。

## 下载

| 平台 | 安装包 | 说明 |
|------|--------|------|
| Windows 10/11 x64 | [AkiLink-v1.2.2-win-x64-setup.exe](https://github.com/AkiroMusic/AkiLink/releases/latest/download/AkiLink-v1.2.2-win-x64-setup.exe) | **推荐** — Inno Setup 安装程序（需 .NET 10 Desktop Runtime） |
| Windows 10/11 x64 | [AkiLink-v1.2.2-win-x64-self-contained.exe](https://github.com/AkiroMusic/AkiLink/releases/latest/download/AkiLink-v1.2.2-win-x64-self-contained.exe) | 单文件，免装运行时，体积更大 |
| Windows 10/11 x64 | [AkiLink-v1.2.2-win-x64-self-contained.zip](https://github.com/AkiroMusic/AkiLink/releases/latest/download/AkiLink-v1.2.2-win-x64-self-contained.zip) | 便携版 — 解压即用，免装运行时 |
| Windows 10/11 x64 | [AkiLink-v1.2.2-win-x64-framework-dependent.exe](https://github.com/AkiroMusic/AkiLink/releases/latest/download/AkiLink-v1.2.2-win-x64-framework-dependent.exe) | 单文件，需 .NET 10 Desktop Runtime |

---

## 功能特性

- **设备发现** — 使用 `AudioPlaybackConnection.GetDeviceSelector()` 扫描已配对的蓝牙音频设备
- **一键连接/断开** — 单击即可建立或断开音频连接
- **实时状态** — 实时监控连接状态变化（已连接/已断开/错误）
- **系统托盘** — 关闭窗口时最小化到托盘，音频持续播放；左键单击恢复窗口
- **音量控制** — 主音量滑块 + 静音切换，与 Windows 系统音频同步
- **音频编码偏好** — 首选编码（自动 / SBC / AAC / aptX / LDAC）、比特率、采样率（44100 / 48000 Hz）与传输模式（均衡 / 最佳音质 / 低延迟）。实际编码由 Windows 与所连接设备协商决定，这些设置是偏好与显示标签，不会强制生效。
- **自动重连** — 设备回到范围内时自动重新连接
- **启动时自动连接** — 可选：启动 AkiLink 时自动连接上次使用的设备
- **开机自动启动** — 登录 Windows 时自动启动（用户级注册表项，可在设置中开关）
- **后台通知** — 连接/意外断开时托盘气泡提示（用户主动断开时不提示）
- **界面本地化** — 英文和中文 UI 语言，运行时一键切换
- **深色主题** — 现代化暗色 UI，卡片式布局

## 架构

```
AkiLink/
├── Converters/          # XAML 值转换器
│   ├── BoolToBrushConverter.cs
│   ├── BoolToVisibilityConverter.cs
│   ├── ConnectionStateToColorConverter.cs
│   ├── InverseBoolConverter.cs
│   ├── ViewToActiveBackgroundConverter.cs
│   ├── ViewToActiveBrushConverter.cs
│   └── ViewTypeToVisibilityConverter.cs
├── Controls/
│   └── CardBorder.cs                # 带内凹发丝线的卡片边框
├── Models/              # 数据模型与枚举
│   ├── AppSettings.cs
│   ├── AudioCodecSettings.cs
│   ├── BluetoothDeviceInfo.cs
│   └── ConnectionQuality.cs
├── Resources/           # 图标、字体与本地化字符串
│   ├── AkiLink.ico                  # 应用图标（多尺寸 16/24/32/48/64/128/256）
│   ├── AkiLink.png                  # 源 PNG（1254×1254，透明背景）
│   ├── Fonts/                       # 9 个内嵌静态 TTF（Plus Jakarta Sans、Fraunces、IBM Plex Mono）
│   ├── Locale.en-US.xaml
│   └── Locale.zh-CN.xaml
├── Services/            # 核心业务逻辑
│   ├── AudioVolumeService.cs        # Windows CoreAudio COM 封装
│   ├── BluetoothAudioService.cs     # WinRT AudioPlaybackConnection
│   ├── IAudioVolumeService.cs
│   ├── IAutoStartService.cs         # 开机自启注册表抽象
│   ├── IBluetoothAudioService.cs
│   ├── IBluetoothPlatform.cs        # WinRT 平台抽象（便于测试）
│   ├── INotificationService.cs      # 桌面通知抽象
│   ├── ISettingsService.cs
│   ├── LocalizationService.cs       # 运行时语言切换
│   ├── RegistryAutoStartService.cs  # HKCU Run 键实现
│   ├── SettingsService.cs           # 合并写盘的 JSON 持久化
│   ├── SystemTrayService.cs         # 系统托盘图标 + 通知
│   └── WinRtBluetoothPlatform.cs
├── Styles/              # XAML 资源与控制模板
│   ├── Brushes.xaml                 # 调色板（深色 + 浅色定义）
│   ├── Controls.xaml                # 所有控件样式
│   └── ModernTheme.xaml             # 主题入口
├── ViewModels/          # MVVM 视图模型
│   └── MainViewModel.cs
├── Views/               # XAML 用户控件
│   ├── SettingsPanel.xaml
│   └── SettingsPanel.xaml.cs
├── docs/                # GitHub Pages 落地页
│   ├── .nojekyll
│   ├── index.html
│   └── assets/                      # palette.css、style.css、tokens.css
├── scripts/
│   └── package.ps1                  # 可复现地构建四类发布资产
├── tests/               # 单元测试（xUnit + Moq）
│   └── AkiLink.Tests/
│       ├── AkiLink.Tests.csproj
│       ├── AudioVolumeServiceComLayoutTests.cs   # 7 个测试
│       ├── IconGeometriesTests.cs                # 7 个测试
│       ├── MainViewModelTests.cs                 # 63 个测试
│       └── SettingsServiceTests.cs               # 6 个测试
├── AkiLink.csproj       # 项目文件（net10.0-windows10.0.19041.0）
├── AkiLink-setup.iss    # Inno Setup 安装脚本
├── App.xaml             # 应用入口 + 资源
├── App.xaml.cs          # 启动 / 关闭 / 单实例编排
├── IconGeometries.cs    # 侧边栏图标 SVG 路径数据
├── MainWindow.xaml      # 主窗口布局
├── MainWindow.xaml.cs   # 窗口生命周期 + 最小化到托盘
├── app.manifest         # DPI 感知（PerMonitorV2）
├── global.json          # .NET SDK 版本锁定（10.0.301，latestPatch）
├── Directory.Build.props
├── LICENSE
├── README.md
└── .gitignore
```

## 环境要求

- **Windows 10**（build 19041+）或 **Windows 11**
- **.NET 10 SDK** — `global.json` 锁定 `10.0.301` 且 `rollForward: latestPatch`，同一 10.0.3xx 补丁带内的更新版本可用
- 支持音频播放连接的蓝牙适配器

## 快速开始

```bash
# 构建
dotnet build

# 运行
dotnet run

# 测试
dotnet test ./tests/AkiLink.Tests/AkiLink.Tests.csproj
```

应用使用 `net10.0-windows10.0.19041.0` 目标框架以访问 WinRT API（`Windows.Devices.Enumeration`、`Windows.Media.Audio`）。

## 构建与打包

四类发布资产由同一个脚本生成：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/package.ps1
```

脚本从 `AkiLink.csproj` 读取版本号，在 `release/` 下生成：

| 产物 | 构建方式 |
|------|----------|
| `AkiLink-v<version>-win-x64-framework-dependent.exe` | `dotnet publish -r win-x64 --self-contained false -p:PublishSingleFile=true` |
| `AkiLink-v<version>-win-x64-self-contained.exe` | `dotnet publish -r win-x64 --self-contained true -p:PublishSingleFile=true` |
| `AkiLink-v<version>-win-x64-self-contained.zip` | 非单文件自包含发布后压缩 |
| `AkiLink-v<version>-win-x64-setup.exe` | 非单文件框架依赖发布 + Inno Setup 6（`ISCC.exe`） |
| `SHA256SUMS-v<version>.txt` | 四个产物的 SHA-256 校验值 |

依赖：.NET 10 SDK、Inno Setup 6（`ISCC.exe` 在 PATH 中，或位于 `%LOCALAPPDATA%\Programs\Inno Setup 6\`）。可用 `-IsccPath <路径>` 指定自定义安装位置，`-KeepStaging` 保留暂存目录。脚本兼容 Windows PowerShell 5.1 与 PowerShell 7。

## 测试

83 个单元测试，涵盖：

- 构造函数初始化与服务订阅
- 设备扫描状态（成功、失败、空结果）
- 设备快照刷新（保留选中项与连接标志，已连接设备不在快照中时仍保留）
- 连接生命周期（连接、断开、自动重连；开启自动重连时 Connect 不会挂起）
- 每设备连接状态（连接标志在真正持有连接的设备上置位/清除）
- 已选设备状态（`HasSelectedDevice` 通知）
- 音量与静音同步（防止无限循环）
- 设置持久化（加载已保存的非默认设置，启动时不会覆盖它们）
- 静音/音量变更持久化到设置（静音切换、外部音量/静音变更）
- 设置合并写盘持久化（后台刷写、原子写入、损坏文件回退）
- 开机自动启动（加载时不触碰注册表；切换时调用自启动服务；通过 `IAutoStartService` mock 验证）
- 本地化（两语言键集合一致、无 WPF Application 时触发 `LanguageChanged`、释放时退订）
- CoreAudio COM 接口布局（GUID、vtable 方法顺序与关键签名与 Windows SDK 头文件一致）
- 编码设置传递
- 连接/断开按钮的 `CanExecute` 逻辑
- 启动自动连接（防护标志、设备匹配、LastDeviceId 持久化）
- 连接/断开的后台通知（以及用户主动断开时的通知抑制）
- 图标几何解析

运行方式：

```bash
dotnet test ./tests/AkiLink.Tests/AkiLink.Tests.csproj
```

## 版本历史

- **v1.2.2** — 最终维护版（83 个测试）。**修复：**(1) `开机自动启动` 在加载设置时不再写入/删除 HKCU Run 项——注册表操作移到 `IAutoStartService` 之后，仅在用户切换开关时执行；(2) 开启自动重连后，`Connect` 会等待永不结束的重连循环，掉线后连接按钮被永久禁用——循环改为后台启动；(3) 修正 `IMMDeviceEnumerator`、`IMMNotificationClient`、`IAudioEndpointVolume` 的 COM 声明以匹配 `mmdeviceapi.h` / `endpointvolume.h`（补 `GetDevice`、`VolumeStepUp/Down`、`GetVolumeStepInfo`，删除不存在的 `SetVolumeStep` 与 `OnQueryRemove`），并用反射测试守护；(4) 失败/取消的连接现在与其它 teardown 一样经 `TrackDispose` 在 MTA 后台线程释放；(5) 已选设备信息区（设备/状态）重新显示——此前绑定到对象类型配 bool 转换器，永远不会可见；(6) 扫描/刷新不再丢失选中设备及其连接状态；(7) 重复启动激活改用命名事件 `AkiLink_Activate_v1` 加窗口标题回退，支持隐藏到托盘的窗口与改名后的可执行文件（如 `AkiLink-v1.2.2-win-x64-self-contained.exe`）；(8) 托盘菜单/提示、窗口按钮提示、启动错误框、设备数、比特率/采样率标签、编码说明与质量标签（`~80 ms (est.)`、`—`、`Auto`）全部本地化并随语言切换刷新；(9) 删除不可达的连接历史面板、`IDialogService`、`CompactNoDevice` 残留及未使用的转换器/样式/画刷；(10) 新增 `scripts/package.ps1` 可复现地生成四类发布资产。**清理说明：** 连接历史面板与 `IDialogService`（自 v1.1 起已不在界面中）被删除，`ViewTypeEqualityConverter`、`BoolToOpacityConverter`、`PercentToSignalOpacityConverter` 一并移除。
- **v1.2.1** — 新增 **开机自动启动** 选项：设置中的开关会在用户级 `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` 键下注册 AkiLink（通过 `Environment.ProcessPath` 获取加引号的完整路径，单文件发布同样适用），登录 Windows 时自动启动。关闭开关即删除注册表项；注册表访问失败会被捕获并记录日志，绝不导致应用崩溃。**已知缺陷（已在 v1.2.2 修复）：** 加载设置时也会无条件写入/删除 Run 项，可能覆盖用户的手动修改或把测试宿主注册为自启动。新增 1 个单元测试（当时共 75 个）。
- **v1.2.0** — 移除实时 VU 电平表功能：删除 `AudioLevelMeterService`、`IAudioLevelMeterService`、`PercentToGridLengthConverter`（该电平表以 33Hz 持续轮询 CoreAudio `IAudioMeterInformation`，即使空闲在托盘也会不断唤醒 CPU——是后台资源消耗的最大来源）；Devices 视图的 LEVEL 卡片、`LevelTitle` 双语键与 6 个电平表测试一并移除（80 → 74 测试）。另外：托盘图标现在支持左键单击显示/恢复窗口（此前只能通过右键菜单或点击气泡）。另有稳定性审计的 9 项健壮性修复：**(1)** 连接操作由 `SemaphoreSlim` 门控 + VM 层 `IsConnecting` 标志双重防护，双击绝不可能创建两个重叠的 `AudioPlaybackConnection`；**(2)** `Disconnect()` 会取消正在进行的连接而非与之竞态；**(3)** 自动重连循环复用同一连接门控，消除导致蓝牙重连循环的手动/自动连接竞态；**(4)** `AudioVolumeService` 实现 `IMMNotificationClient`，当系统默认播放设备变化（插入耳机、切换输出）时自动重绑音量端点，无需重启应用；**(5)** `SettingsService.Dispose` 现在对进行中的落盘做有界等待（`Save`/`FlushLoopAsync` 增加 `_disposed` 防护），退出时最终设置写入不再可能丢失或挂起；**(6)** `Connect()` 预先捕获目标设备，await 期间切换选中设备不再污染已连接设备记账；**(7)** `FireOnUiThread` 在关闭期间不再于 UI 线程外内联修改可观察状态——改为记录日志并丢弃；**(8)** `T()` 容忍外部错误字符串中的杂散 `{`（不再因 `FormatException` 丢失状态更新）；**(9)** 音量/静音事件仅在值真正变化时触发（不再有重复通知风暴）。
- **v1.1.8** — 三个新功能：**启动自动连接**（设置中新增 `AutoConnectOnStartup` 开关，每次成功连接后持久化 `LastDeviceId`，主窗口显示后触发 `TryAutoConnectAsync` —— 扫描并合并进 `Devices` 集合、按保存的设备 ID 匹配后自动连接，尽力而为、失败静默容忍）；**后台通知**（新增 `INotificationService` 抽象，由 `SystemTrayService.ShowBalloonTip` 实现，连接与意外断开时弹出托盘气泡，`_userInitiatedDisconnect` 标志在用户主动断开时抑制断开提示）；以及实时 VU 电平表（v1.2.0 已移除）。新增 15 个单元测试（当时共 80 个）。
- **v1.1.7** — "Ethereal Glass" 重新设计：界面全面落地 Aki Design System —— 界面文本用 Plus Jakarta Sans、卡片标题用 Fraunces（衬线）、数值用 IBM Plex Mono（9 个静态 TTF 通过 pack URI 内嵌，name 表已修复保证字体族可靠加载）；全新暗色配色（`#0E1016` 背景、`#171A23`/`#212531` 表面、`#6C8CFF` 主色、`#A78BFA` 次色）；卡片为 24px 圆角 + 24px 内边距，发丝边框外加新增 `CardBorder` 控件绘制的 5px 内凹发丝线（双框效果）；侧边栏升级为 Material 3 导航栏（80px 宽、52px 按钮、圆角 14、图标 21px、标签 10px），激活项带主色淡彩药丸；新增 40px 磨砂玻璃标题栏与 28px 玻璃状态栏；两个环境光晕渐变（左上主色、右下次色）取代旧的静态星星背景；音量百分比按数值规则改用 IBM Plex Mono 渲染。
- **v1.1.6** — 全新应用图标，透明背景：图标源改为 1254×1254 ARGB PNG，`.ico` 重新生成为规范的多尺寸集合（16/24/32/48/64/128/256），取代原来只有 16×16 单帧的旧图标，使 exe、任务栏、系统托盘图标在任何 DPI 下都清晰锐利；标题栏图标也受益于 alpha 通道。
- **v1.1.5** — 单实例守卫 + UI 打磨：通过进程生命周期持有的命名 Mutex 强制单实例运行 —— 再次启动时会恢复并置前已有窗口后退出，杜绝重复进程、重复托盘图标以及同一适配器上冲突的 `AudioPlaybackConnection`；移除头部栏（应用标题 + 连接状态），布局更紧凑；装饰性星星背景去掉动画（整段 `<Window.Triggers>` 故事板与每颗星的缩放变换已删除），8 颗星改为固定在右下角、0.12 透明度静态显示；设备列表新增每设备"已连接"状态行（绿点 + 标签 + 实时编码），通过独立的 `_connectedDevice` 字段追踪，即使连接与断开之间切换了选中设备也能正确清除标志（新增 4 个测试）；音质指南卡片重设计为扁平信息面板（左侧强调色竖条 + TIP 徽章，新增 `QualityGuideBadge` 键，中英双语）；滚动条瘦身（6px → 3px，滑块 24px → 12px），设置列表内容不再水平拉伸。
- **v1.1.4** — 修复 10 项审计问题：托盘"退出"不再残留僵尸窗口（通过 `AllowClose` 门控实现真正退出）；静音切换与外部音量/静音变更现在都会持久化；设置写入合并到后台线程并以原子方式替换文件（拖动滑块不再逐次同步写盘阻塞 UI 线程），退出时同步落盘；最大化时尊重副显示器工作区；CoreAudio COM 对象在每条初始化失败路径上都会释放（无 RCW 泄漏）；`BluetoothAudioService` 增加已释放保护、状态处理器防御性 try/catch 与有界的 teardown 等待超时；补充 Windows 11 兼容 GUID 说明（Win11 与 Win10 共用同一 GUID）。同时将 `IDialogService` 接入 DI，并新增 15 个单元测试（48 个 MainViewModel + 6 个 SettingsService）覆盖持久化与合并写盘行为。
- **v1.1.3** — 修复音量滑块与用户输入"打架"：CoreAudio 回调现在通过专属 `AppEventContext` GUID 过滤掉应用自身的音量/静音变更（拖动滑块不再被回调回写导致回弹）；滑块同时显式设置 `SmallChange="0.01"` / `LargeChange="0.1"` —— WPF 默认两者均为 `1.0`，在 `Maximum=1` 时一次点击轨道会直接跳到 0% 或 100%。轨道点击区域从 4px 加高到 32px，且轨道背景改为在 Track 之前声明，使 4px 横条渲染在 16px 圆点之后而非穿过圆点。经 COM 层探针、端到端事件夹具、WPF 命令探针三重实证（点击轨道 ±10%、键盘 ±1%、零回声回写）。
- **v1.1.2** — 修复蓝牙重连循环与设备损坏：连接 teardown 串行化（`TrackDispose` / `WaitForPendingDisposeAsync`），确保新的 `AudioPlaybackConnection` 绝不在上一个仍存活时创建；退出时有限阻塞等待 teardown 完成，防止 A2DP 半开链路；自动重连循环加入指数退避（5s → 60s 封顶），避免重复 `StartAsync` 触发的 Windows 11 已知 fastfail 崩溃。真机验证 10 轮连接/断开：设备名完整、退出无残留、Windows 事件日志零错误。
- **v1.1.1** — 修复启动时设置被覆盖（`Volume=0` / `Language=en-US` 等部分默认值在启动时覆盖已保存设置），并修复 `isMuted:true` 启动崩溃：`IAudioEndpointVolume` 按本机 vtable 顺序重排，所有 CoreAudio COM 接口改用 `[ComImport]` + `[InterfaceType(InterfaceIsIUnknown)]` + `[PreserveSig]`，使 CCW 回调 vtable 按接口声明顺序构建（修复 `audioses.dll` 在 `OnNotify` 返回后的本机访问冲突，见 dotnet/runtime#127512）。
- **v1.1** — 三栏侧边栏布局、DI 容器、设置持久化、自定义标题栏；移除精简浮窗与连接历史面板。
- **v1.0** — 初版发布。

> `v1.1`–`v1.1.3` 仅打了 tag，没有预编译产物；对应的 GitHub Release 只有构建说明，可从各 tag 源码自行构建。预编译资产从 `v1.1.4` 开始提供。

## 技术栈

| 层 | 技术 |
|---|---|
| UI 框架 | WPF (.NET 10) |
| 架构模式 | MVVM (CommunityToolkit.Mvvm) |
| 蓝牙 API | WinRT `AudioPlaybackConnection` |
| 音频音量 | Windows CoreAudio COM (IMMDeviceEnumerator) |
| 系统托盘 | Hardcodet.NotifyIcon.Wpf |
| 测试框架 | xUnit + Moq |
| 打包 | dotnet publish + Inno Setup 6 |
| 图标工具 | PowerShell System.Drawing（PNG → 多尺寸 ICO） |

## 许可证

MIT — 见 [LICENSE](LICENSE)。

---

*以纪律精心打磨。ulw*
