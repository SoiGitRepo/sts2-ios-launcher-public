using STS2Mobile.Platform;

namespace STS2Mobile.Launcher;

/// <summary>
/// Presentation logic, labels and state transitions for the launcher's Settings screen,
/// which shares <c>phone-graphics.json</c> with in-game Settings &gt; Graphics and <c>appearance</c>
/// with <see cref="LauncherAppearance"/>.
/// </summary>
public static class SettingsScreen
{
    public static string Heading => Loc.T("Settings");
    public static string AppearanceSection => Loc.T("Appearance");
    public static string DisplaySection => Loc.T("Display & orientation");
    public static string PerformanceSection => Loc.T("Performance & battery");

    public static string AppearanceFooter => Loc.T("Follows iOS Appearance when set to System. Changes apply right away.");

    public static string[] AppearanceOptions => [Loc.T("System"), Loc.T("Light"), Loc.T("Dark")];
    public static string[] OrientationOptions => [Loc.T("Start in Landscape"), Loc.T("Start in Portrait")];
    public static string[] ScreenFitOptions => [Loc.T("Safe area"), Loc.T("Full screen")];
    public static string[] PresetOptions => [Loc.T("Off"), Loc.T("Balanced"), Loc.T("Maximum")];
    public static string[] PresetOptionsWithCustom => [Loc.T("Off"), Loc.T("Balanced"), Loc.T("Maximum"), Loc.T("Custom")];
    public static string[] ResolutionOptions => ["100%", "83%", "67%"];

    public static string HapticsButton => Loc.T("In-game haptics");
    public static string HapticsSubtitle => Loc.T("Taptic feedback for cards, choices, purchases, and the map");
    public static string LowerIdleButton => Loc.T("Lower FPS when idle");
    public static string CoolDownButton => Loc.T("Cool down when hot");
    public static string LowerIdleSubtitle => Loc.T("Drops to 30 fps while you are not touching the screen");
    public static string ResolutionPendingNote => Loc.T("Reopen to apply");
    public static string PerformanceFooter =>
        Loc.T("Battery saver presets update the choices below together. Render resolution is read when the app opens, so a change takes effect after reopening the app.");

    public static string CoolDownSubtitle(string device = "iPhone") =>
        Loc.T("Lowers frame rate when this {0} gets warm", device);

    public static string DisplayFooter =>
        Loc.T("You can also switch Portrait Mode, Screen Fit, and Haptics live in-game under Settings > Graphics.");

    public static string ScreenFitHelp(PhoneGraphicsSettings settings) =>
        settings.StartInPortrait
            ? Loc.T("Applies when playing in landscape. Safe area adds black side bars beside the notch or Dynamic Island; Full screen stretches edge-to-edge.")
            : settings.ScreenFit == ScreenFit.FullScreen
                ? Loc.T("Full screen stretches landscape edge-to-edge across the entire display; HUD edges may sit near the notch or rounded corners.")
                : Loc.T("Safe area adds black side bars beside the notch or Dynamic Island so nothing at the edges is clipped.");

    public static string[] BatteryPresetOptions(PhoneGraphicsSettings settings) =>
        settings.Preset == BatteryPreset.Custom ? PresetOptionsWithCustom : PresetOptions;

    public static int BatteryPresetIndex(PhoneGraphicsSettings settings) => (int)settings.Preset;

    public static bool IsResolutionPending(PhoneGraphicsSettings settings, double appliedFactor) =>
        Math.Abs(settings.ResolutionFactor - appliedFactor) >= 0.001;

    /// <summary>Updates launch orientation in <see cref="PhoneGraphicsSettings"/> without altering other choices.</summary>
    public static PhoneGraphicsSettings WithStartInPortrait(PhoneGraphicsSettings settings, bool startInPortrait) =>
        startInPortrait
            ? settings.WithPortraitMode(true).WithPortraitDefault(true)
            : settings.WithPortraitMode(false);

    /// <summary>Applies a segment index from <see cref="AppearanceOptions"/>.</summary>
    public static LauncherAppearanceMode AppearanceForIndex(int index) => index switch
    {
        1 => LauncherAppearanceMode.Light,
        2 => LauncherAppearanceMode.Dark,
        _ => LauncherAppearanceMode.System,
    };

    /// <summary>Applies a segment index from <see cref="ScreenFitOptions"/>.</summary>
    public static ScreenFit ScreenFitForIndex(int index) =>
        index == 1 ? ScreenFit.FullScreen : ScreenFit.SafeArea;

    /// <summary>Applies a segment index from <see cref="PresetOptions"/> (Custom leaves settings unchanged).</summary>
    public static PhoneGraphicsSettings WithBatteryPresetIndex(PhoneGraphicsSettings settings, int index) => index switch
    {
        0 => settings.WithPreset(BatteryPreset.Off),
        1 => settings.WithPreset(BatteryPreset.Balanced),
        2 => settings.WithPreset(BatteryPreset.Maximum),
        _ => settings,
    };

    /// <summary>Applies a segment index from <see cref="ResolutionOptions"/>.</summary>
    public static PhoneGraphicsSettings WithResolutionIndex(PhoneGraphicsSettings settings, int index) => index switch
    {
        0 => settings with { Resolution = RenderResolution.Full },
        1 => settings with { Resolution = RenderResolution.Reduced },
        2 => settings with { Resolution = RenderResolution.Low },
        _ => settings,
    };

    public static string Summary(LauncherAppearanceMode appearance, PhoneGraphicsSettings settings) =>
        Loc.T("Appearance {0}, {1}, Screen fit {2}, Haptics {3}, Battery saver {4}.",
            LauncherAppearance.Label(appearance),
            settings.StartInPortrait ? Loc.T("Start in Portrait") : Loc.T("Start in Landscape"),
            settings.ScreenFit == ScreenFit.FullScreen ? Loc.T("Full screen") : Loc.T("Safe area"),
            settings.HapticsEnabled ? Loc.T("On") : Loc.T("Off"),
            Loc.T(settings.Preset.ToString()));
}
