using System.ComponentModel;
using System.Globalization;
using System.Windows;

namespace AkiLink.Services;

/// <summary>
/// Provides runtime language switching by swapping locale ResourceDictionaries.
/// The merged dictionaries in Application.Current.Resources are updated with
/// the chosen locale's resources. XAML binds to strings via DynamicResource.
/// </summary>
public sealed class LocalizationService : INotifyPropertyChanged
{
    public static LocalizationService Instance { get; } = new();

    private const string DefaultCulture = "en-US";
    private string _currentCulture = DefaultCulture;

    /// <summary>
    /// Current culture code, e.g. "en-US" or "zh-CN".
    /// </summary>
    public string CurrentCulture
    {
        get => _currentCulture;
        private set
        {
            if (_currentCulture == value) return;
            _currentCulture = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentCulture)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Raised after CurrentCulture changes so code-behind can refresh non-XAML strings.</summary>
    public event Action? LanguageChanged;

    private LocalizationService() { }

    /// <summary>
    /// Resolve a localized string by key from the merged locale dictionary.
    /// Works without a WPF Application (unit tests) by falling back to the key.
    /// </summary>
    public static string GetString(string key, params object[] args)
    {
        var template = Application.Current?.TryFindResource(key) as string;
        if (template == null) return key;
        if (args.Length == 0) return template;
        try
        {
            return string.Format(template, args);
        }
        catch (FormatException)
        {
            // External strings (Bluetooth/WinRT error messages) can contain
            // stray '{' that break string.Format — fall back to the raw template.
            return template;
        }
    }

    /// <summary>
    /// Change the application UI language. Loads the matching ResourceDictionary
    /// and replaces the existing locale dictionary in app resources.
    /// </summary>
    public void ChangeLanguage(string culture)
    {
        if (culture != "en-US" && culture != "zh-CN")
            culture = DefaultCulture;

        var app = Application.Current;
        if (app != null)
        {
            var localeUri = new Uri($"Resources/Locale.{culture}.xaml", UriKind.Relative);
            var newDict = new ResourceDictionary { Source = localeUri };

            // Find and replace the existing locale dictionary (by Source containing "/Locale.").
            var merged = app.Resources.MergedDictionaries;
            for (int i = merged.Count - 1; i >= 0; i--)
            {
                var dict = merged[i];
                if (dict.Source != null && dict.Source.OriginalString.Contains("/Locale."))
                {
                    merged.RemoveAt(i);
                    break;
                }
            }

            merged.Add(newDict);
        }

        var changed = !string.Equals(_currentCulture, culture, StringComparison.OrdinalIgnoreCase);
        CurrentCulture = culture;
        CultureInfo.CurrentUICulture = new CultureInfo(culture);
        CultureInfo.CurrentCulture = new CultureInfo(culture);

        if (changed)
        {
            LanguageChanged?.Invoke();
        }
    }
}
