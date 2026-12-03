using STS2Mobile.Platform;

namespace STS2Mobile.Launcher;

/// <summary>
/// What the launcher says about the Steam sign-in when mods with code are on. A launch with code mods holds the sign-in only when the
/// player chose Steam multiplayer before Play, and needs the Face ID or passcode lock on it. The labels are also what
/// <c>STS2_AUTO_TAP</c> presses.
/// </summary>
public static class ModSignIn
{
    public static string Heading => Loc.T("Mods with code");
    public static string LockQuestion => Loc.T("Mods with code are on. A code mod runs with the app's access, so playing with one needs the Face ID or passcode lock on your Steam sign-in: then no mod can use the sign-in without you seeing the prompt. Turn the lock on and play?");
    public static string LockConfirm => Loc.T("Turn on the lock and play");
    public static string LockCancel => Loc.T("Cancel");
    public static string NoPasscode => Loc.T("This iPhone has no passcode, so your Steam sign-in cannot be locked and a code mod can read it without a prompt. Set a passcode in Settings to lock it.");

    public static string NoPasscodeFor(string device = "iPhone") =>
        Loc.T("This {0} has no passcode, so your Steam sign-in cannot be locked and a code mod can read it without a prompt. Set a passcode in Settings to lock it.", device);

    public static string MultiplayerButton => Loc.T("Steam multiplayer this launch");
    public static string MultiplayerOn => Loc.T("On: mods can use Steam lobbies. Face ID unlocks your sign-in once, when you press Play. If Steam disconnects, reopen the app");
    public static string MultiplayerOff => Loc.T("Off: the game gets no Steam connection, so mods cannot use your sign-in. Mods that use Steam lobbies need it on");

    public static string SigningIn => Loc.T("Signing in to Steam for multiplayer...");
    public static string NotSignedIn => Loc.T("Not signed in to Steam");
    public static string PlayWithout => Loc.T(" Or turn off Steam multiplayer to play without it.");

    public static string Starting(bool steamMultiplayer) => steamMultiplayer
        ? Loc.T("Starting the game with Steam multiplayer...")
        : Loc.T("Starting the game without Steam multiplayer...");
}