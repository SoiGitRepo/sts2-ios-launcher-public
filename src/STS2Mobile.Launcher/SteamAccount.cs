using STS2Mobile.Platform;

namespace STS2Mobile.Launcher;

/// <summary>What the Steam account screen says about locking the stored sign-in with Face ID, Touch ID or the passcode.</summary>
public static class SteamAccount
{
    public static string Working => Loc.T("Changing the lock on the Steam sign-in...");
    public static string NotChanged => Loc.T("The lock on the Steam sign-in was not changed. Try again.");
    public static string NoPasscode => Loc.T("This iPhone has no passcode, so the Steam sign-in cannot be locked. Set a passcode in Settings, then turn the lock on again.");

    public static string NoPasscodeFor(string device = "iPhone") =>
        Loc.T("This {0} has no passcode, so the Steam sign-in cannot be locked. Set a passcode in Settings, then turn the lock on again.", device);

    public static string LockButton(bool lockToken) => lockToken
        ? Loc.T("Turn off the Face ID or passcode lock")
        : Loc.T("Turn on the Face ID or passcode lock");

    public static string Describe(bool lockToken, bool tokenLocked, string device = "iPhone") => (lockToken, tokenLocked) switch
    {
        (true, true) => Loc.T("The app asks for Face ID or your passcode before using Steam, such as downloads, Workshop, or Steam Cloud. Offline play does not prompt."),
        (true, false) => Loc.T("Set a passcode in Settings on this {0} to lock your Steam sign-in.", device),
        _ => Loc.T("Steam downloads, Workshop, and Steam Cloud connect without prompting."),
    };
}