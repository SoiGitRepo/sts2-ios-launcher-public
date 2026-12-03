using STS2Mobile.Platform;

namespace STS2Mobile.Launcher;

/// <summary>Which first screen the launcher shows: nothing goes to Steam until the player chooses on it.</summary>
public enum EntryKind
{
    /// <summary>No stored sign-in: the ways to sign in.</summary>
    SignIn,
    /// <summary>Signed in, with no game to play: the way to get one.</summary>
    GetGame,
    /// <summary>Signed in, with a game: Play, and a row for each thing the player can look after.</summary>
    Home,
}

/// <summary>Where things stand when the launcher shows its first screen.</summary>
/// <param name="SignedIn">A sign-in is stored on this iPhone.</param>
/// <param name="AccountName">The stored sign-in's account name, if known.</param>
/// <param name="NoGameReason">Why there is no game to play, or null when there is one.</param>
/// <param name="DownloadUnderWay">A download was started and has not finished, so it can carry on.</param>
/// <param name="InstalledVersion">The game version on this iPhone, as the player knows it, or null.</param>
/// <param name="InstalledBranch">Stable or Beta, if known.</param>
/// <param name="UpdateAvailable">Steam's build of that branch, as the version screen last saw it, is another one.</param>
/// <param name="OwnershipConfirmed">The stored sign-in has passed Steam's ownership check, so Play needs no connection.</param>
/// <param name="ModChangesPending">Mod changes were saved that take effect when the app opens again.</param>
/// <param name="UnlockAllQueued">Unlock all is queued for the next game start, from the Tools screen.</param>
/// <param name="AppVersion">The app's own version, where iOS says it.</param>
/// <param name="CodeModsOn">This launch's game loads mods with code.</param>
/// <param name="SteamMultiplayer">The player chose Steam multiplayer for this launch, which only a launch with code mods asks.</param>
public sealed record LauncherFacts(bool SignedIn, string? AccountName, string? NoGameReason, bool DownloadUnderWay, string? InstalledVersion,
    string? InstalledBranch = null, bool UpdateAvailable = false, bool ModsEnabled = false, bool OwnershipConfirmed = false, bool ModChangesPending = false,
    bool UnlockAllQueued = false, string? AppVersion = null, bool CodeModsOn = false, bool SteamMultiplayer = false, string Device = "iPhone");

/// <summary>One row of the home screen: what it is about, and how that stands now. The label is also the button the row is.</summary>
public sealed record HomeRow(string Label, string Value);

/// <summary>What the first screen says and offers, decided here so the view only draws it.</summary>
/// <param name="Status">The sentence under the heading.</param>
/// <param name="PrimaryAction">The label of the button at the bottom.</param>
/// <param name="Rows">The home screen's rows, top to bottom; empty on the other screens.</param>
/// <param name="OfferSignInAgain">The last attempt failed and the stored sign-in may be why, so another sign-in is offered.</param>
/// <param name="OfferGameVersion">The game version screen is reachable from here.</param>
/// <param name="SteamMultiplayer">The home screen's Steam multiplayer choice for this launch, or null where it is not offered.</param>
public sealed record EntryScreen(EntryKind Kind, string Heading, string Status, string PrimaryAction, IReadOnlyList<HomeRow> Rows, bool OfferSignInAgain, bool OfferGameVersion,
    bool? SteamMultiplayer = null)
{
    public static string Welcome => Loc.T("Sign in to Steam to verify that you own the game.\nThis app keeps its saves in its own iPhone sandbox.");
    public static string WelcomeNoGame => Loc.T("Sign in to Steam to download the game you own.\nThis app holds none of it, and keeps its saves in its own iPhone sandbox.");
    public static string NoGame => Loc.T("The game is not on this iPhone yet.");
    public static string DownloadUnderWay => Loc.T("The download stopped before it finished.\nIt carries on from where it was.");
    public static string Ready => Loc.T("The game is on this iPhone. Nothing is sent to Steam until you press Play.");
    public static string ReadyOffline => Loc.T("The game is on this iPhone. Play needs no connection to Steam, so it works offline too.");

    public static string WelcomeText(string device = "iPhone") =>
        Loc.T("Sign in to Steam to verify that you own the game.\nThis app keeps its saves in its own {0} sandbox.", device);
    public static string WelcomeNoGameText(string device = "iPhone") =>
        Loc.T("Sign in to Steam to download the game you own.\nThis app holds none of it, and keeps its saves in its own {0} sandbox.", device);
    public static string NoGameText(string device = "iPhone") => Loc.T("The game is not on this {0} yet.", device);
    public static string ReadyText(string device = "iPhone") =>
        Loc.T("The game is on this {0}. Nothing is sent to Steam until you press Play.", device);
    public static string ReadyOfflineText(string device = "iPhone") =>
        Loc.T("The game is on this {0}. Play needs no connection to Steam, so it works offline too.", device);

    public static string GameVersionRow => Loc.T("Game version");
    public static string CloudSavesRow => Loc.T("Cloud saves");
    public static string AccountRow => Loc.T("Steam account");
    public static string ModsRow => Loc.T("Mods");
    public static string SettingsRow => Loc.T("Settings");
    public static string ToolsRow => Loc.T("Tools");
    public static string AboutRow => Loc.T("About");

    /// <summary>The first screen for <paramref name="facts"/>.</summary>
    /// <param name="message">Said instead of the usual sentence, for example why the last attempt stopped.</param>
    /// <param name="failed">The message is why the last attempt failed.</param>
    public static EntryScreen For(LauncherFacts facts, string? message = null, bool failed = false)
    {
        string device = facts.Device;
        if (!facts.SignedIn)
            return new(EntryKind.SignIn, Loc.T("Sign in to Steam"), message ?? (facts.NoGameReason == null ? WelcomeText(device) : WelcomeNoGameText(device)), "", [], false, false);
        if (facts.NoGameReason != null)
        {
            string status = message ?? (facts.DownloadUnderWay ? DownloadUnderWay : facts.NoGameReason);
            string action = facts.DownloadUnderWay ? Loc.T("Continue the download") : Loc.T("Download the game");
            return new(EntryKind.GetGame, Loc.T("Get the game"), status, action, [], failed, facts.DownloadUnderWay);
        }
        HomeRow[] rows =
        [
            new(GameVersionRow, facts.UpdateAvailable ? Loc.T("Update available")
                : facts.InstalledVersion is { } version ? "v" + version + (string.IsNullOrEmpty(facts.InstalledBranch) ? "" : " " + facts.InstalledBranch) : Loc.T("On this {0}", device)),
            new(CloudSavesRow, ""),
            new(AccountRow, facts.AccountName ?? Loc.T("Signed in")),
            new(ModsRow, facts.ModChangesPending ? Loc.T("Changes apply after reopening") : facts.ModsEnabled ? Loc.T("On") : Loc.T("Off")),
            new(SettingsRow, ""),
            new(ToolsRow, ToolsScreen.RowValue(facts.UnlockAllQueued)),
            new(AboutRow, facts.AppVersion ?? ""),
        ];
        return new(EntryKind.Home, "Slay the Spire 2", message ?? (facts.OwnershipConfirmed ? ReadyOfflineText(device) : ReadyText(device)), Loc.T("Play"), rows, failed, true,
            facts.CodeModsOn ? facts.SteamMultiplayer : null);
    }
}