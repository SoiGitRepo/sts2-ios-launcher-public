namespace STS2Mobile.Platform;

/// <summary>The launcher's language: follow iOS, English, or Simplified Chinese.</summary>
public enum LauncherLanguage
{
    System = 0,
    English = 1,
    Chinese = 2,
}

/// <summary>
/// Persisted launcher language in <c>Documents/launcher/language</c>, and the lookup every user-visible launcher string goes
/// through. The English text is the key: when the launcher shows Simplified Chinese and a translation exists for that exact
/// text, <see cref="T(string)"/> returns it; otherwise it returns the English unchanged, so a missing entry never blanks the UI.
/// </summary>
public static class Loc
{
    public const string FileName = "language";
    /// <summary><c>STS2_LANGUAGE=system|english|chinese</c> overrides the saved choice, for previews.</summary>
    public const string EnvOverride = "STS2_LANGUAGE";

    private static bool _chinese;

    /// <summary>The launcher is drawing its text in Simplified Chinese.</summary>
    public static bool IsChinese => _chinese;

    /// <summary>Resolves the language to draw in. Call once before the first screen is built, and again when the choice changes.</summary>
    /// <param name="saved">The player's saved choice.</param>
    /// <param name="systemLocale">iOS's preferred language, such as "zh-Hans-CN"; only its "zh" prefix matters.</param>
    public static void Apply(LauncherLanguage saved, string? systemLocale)
    {
        LauncherLanguage effective = Parse(Environment.GetEnvironmentVariable(EnvOverride)) ?? saved;
        _chinese = effective == LauncherLanguage.Chinese
            || effective == LauncherLanguage.System && (systemLocale ?? "").StartsWith("zh", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>The text to draw for <paramref name="english"/>: its Chinese translation, or the English itself.</summary>
    public static string T(string english) =>
        _chinese && LocZh.Text.TryGetValue(english, out string? chinese) ? chinese : english;

    /// <summary>A format string's Chinese translation filled with <paramref name="arguments"/>, or the English format filled.</summary>
    public static string T(string english, params object[] arguments) => string.Format(T(english), arguments);

    /// <summary>Missing, unreadable or unknown values default to <see cref="LauncherLanguage.System"/>.</summary>
    public static LauncherLanguage Read(string launcherFolder)
    {
        try
        {
            return Parse(File.ReadAllText(Path.Combine(launcherFolder, FileName))) ?? LauncherLanguage.System;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            return LauncherLanguage.System;
        }
    }

    /// <summary>Atomically writes the player's language choice into <paramref name="launcherFolder"/>.</summary>
    public static void Write(string launcherFolder, LauncherLanguage language)
    {
        Directory.CreateDirectory(launcherFolder);
        string path = Path.Combine(launcherFolder, FileName);
        string temporary = path + ".partial";
        File.WriteAllText(temporary, Format(language) + "\n");
        File.Move(temporary, path, overwrite: true);
    }

    public static LauncherLanguage? Parse(string? value) => value?.Trim().ToLowerInvariant() switch
    {
        "system" => LauncherLanguage.System,
        "english" or "en" => LauncherLanguage.English,
        "chinese" or "zh" or "zh-hans" or "zh-cn" => LauncherLanguage.Chinese,
        _ => null,
    };

    public static string Format(LauncherLanguage language) => language switch
    {
        LauncherLanguage.English => "english",
        LauncherLanguage.Chinese => "chinese",
        _ => "system",
    };

    /// <summary>The option as the language picker shows it.</summary>
    public static string Label(LauncherLanguage language) => language switch
    {
        LauncherLanguage.English => "English",
        LauncherLanguage.Chinese => "简体中文",
        _ => T("System"),
    };
}