namespace AkiLink.Services;

/// <summary>
/// Registers or removes the per-user Windows auto-start entry. Abstracted so
/// ViewModel tests never touch the real HKCU Run key.
/// </summary>
public interface IAutoStartService
{
    void SetEnabled(bool enabled);
}
