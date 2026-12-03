using System.Globalization;
using STS2Mobile.GamePatcher;
using STS2Mobile.Platform;

namespace STS2Mobile.Launcher;

/// <summary>What the player reads about getting the game: plain sentences that say what happened to their files and what to do.</summary>
public static class GameInstallMessages
{
    public static string Kept => Loc.T("Your saves and Steam sign-in stay on this iPhone.");
    public static string ChooseVersion => Loc.T("Which version of the game do you want?\nSteam's normal version (Stable), or its beta. Saves do not always move between them.");
    public static string Untested => Loc.T("This build has not been tested with this app. The app patches it on this iPhone after the download, and if a change the game needs cannot be made to this build, it tells you then.");
    public static string UntestedChecked => Loc.T("This build has not been tested with this app, but its code was checked first: every change the game needs fits it, and it has everything the app's code uses.");
    public static string BetaToStable => Loc.T("Saves made in the beta may not open in Stable.");
    private const double Gigabyte = 1_000_000_000;

    public static string KeptOn(string device = "iPhone") => Loc.T("Your saves and Steam sign-in stay on this {0}.", device);

    public static string UntestedOn(string device = "iPhone") =>
        Loc.T("This build has not been tested with this app. The app patches it on this {0} after the download, and if a change the game needs cannot be made to this build, it tells you then.", device);

    public static string Gb(long bytes) => string.Create(CultureInfo.InvariantCulture, $"{bytes / Gigabyte:0.0} GB");

    public static string Mb(long bytes) => string.Create(CultureInfo.InvariantCulture, $"{Math.Max(1, bytes / 1_000_000)} MB");

    /// <summary>The branch as the player knows it: Stable or Beta.</summary>
    public static string Name(string branch) => branch == GameInstaller.BetaBranch ? Loc.T("Beta") : Loc.T("Stable");

    /// <summary>Which build, and whether this app has tested it: "v0.114.0, tested" or "build 23811903, untested".</summary>
    public static string Describe(GameVersionCheck check) => check.Profile is { } profile
        ? Loc.T("v{0}, tested", profile.Version)
        : check.Build is { BuildId: > 0 } build ? Loc.T("build {0}, untested", build.BuildId) : Loc.T("untested");

    /// <summary>Why this version cannot be used, with nothing changed.</summary>
    public static string Problem(GameVersionCheck check, string name, string device = "iPhone") => check.Problem switch
    {
        GameVersionProblem.NotEnoughSpace => Loc.T("The {0} version needs {1} free and this {2} has {3}, so nothing was downloaded or deleted.\nFree up some space and try again.", name, Gb(check.RequiredBytes), device, Gb(check.AvailableBytes)),
        GameVersionProblem.CannotRun => Loc.T("{0} Only its code was fetched to check that, and nothing else was downloaded or deleted.", CannotRun(check, name)),
        _ => Loc.T("Steam has no {0} version for this account, so nothing was downloaded or deleted.", name),
    };

    /// <summary>The same for neither version, which leaves the player nothing to choose.</summary>
    public static string NeitherUsable(GameVersionCheck normal, GameVersionCheck beta, string device = "iPhone") =>
        Short(normal, "Stable", device) + "\n" + Short(beta, "Beta", device) + "\n"
        + (normal.CodeChecked || beta.CodeChecked
            ? Loc.T("Only code was fetched for the check, and nothing else was downloaded or deleted.")
            : Loc.T("Nothing was downloaded or deleted."));

    /// <summary>Asked before anything is deleted or fetched.</summary>
    /// <param name="installed">The installed game, when this replaces it; null when there is none, or only part of a download.</param>
    /// <param name="other">The version that cannot be used, when that is why the player is not choosing. Null when they chose.</param>
    public static string Confirm(GameVersionCheck check, long downloadBytes, bool replacesGame, InstalledBuild? installed = null, GameVersionCheck? other = null, string? otherName = null, string device = "iPhone")
    {
        string name = Name(check.Build!.Branch);
        string what = $"{Describe(check)}, {Gb(downloadBytes)}";
        string first = replacesGame
            ? Loc.T("This deletes the game on this {0}{1}, then downloads Steam's {2} version ({3}).",
                device, installed == null ? "" : " (" + Describe(installed) + ")", name, what)
            : Loc.T("Download Steam's {0} version ({1})?", name, what);
        var lines = new List<string> { first };
        if (other != null) lines.Add(Short(other, otherName!, device));
        if (IsSwitch(installed, check.Build.Branch))
            lines.Add((installed!.Branch == GameInstaller.BetaBranch && check.Build.Branch == GameInstaller.NormalBranch ? BetaToStable + " " : "")
                + Loc.T("Your saves are copied to a backup before anything is deleted."));
        if (!check.Tested) lines.Add(UntestedNote(check, device));
        if (LeftOutNote(check) is { } leftOut) lines.Add(leftOut);
        lines.Add(Loc.T("Setting it up needs {0} free for a while. {1}", Gb(check.RequiredBytes), KeptOn(device)));
        return string.Join("\n", lines);
    }

    /// <summary>The installed game came from the other branch, so replacing it is a switch, and the saves are backed up first.</summary>
    public static bool IsSwitch(InstalledBuild? installed, string branch) => installed is { Branch.Length: > 0 } && installed.Branch != branch;

    /// <summary>The installed game, as the version screen and the confirmations name it: "v0.114.0, Beta, tested".</summary>
    public static string Describe(InstalledBuild installed)
    {
        string branch = InstalledBuild.BranchName(installed.Branch);
        return Loc.T("v{0}{1}, {2}", installed.Version, branch.Length > 0 ? ", " + branch : "", installed.Tested ? Loc.T("tested") : Loc.T("untested"));
    }

    /// <param name="gameBytes">What deleting frees, or null for a download under way, whose partial files have their final length but not that much on disk.</param>
    public static string ConfirmDelete(long? gameBytes, string device = "iPhone") => gameBytes is { } bytes
        ? Loc.T("Delete the game from this {0}? That frees {1}.\n{2} Playing again means downloading it again.", device, Gb(bytes), KeptOn(device))
        : Loc.T("Delete what was downloaded so far?\n{0} Playing means downloading the game from the start.", KeptOn(device));

    public static string Deleted => DeletedOn();

    public static string DeletedOn(string device = "iPhone") => Loc.T("The game was deleted. {0}", KeptOn(device));

    /// <summary>The result the player sees once every file is in.</summary>
    /// <param name="version">The game's version, from the release information the download brought.</param>
    /// <param name="backup">Where the saves were copied before a switch, or null.</param>
    public static Notice Downloaded(GameVersionCheck check, string version, long downloadBytes, string? backup = null, string device = "iPhone") => Notice.Success(Loc.T("Download complete"),
        Loc.T("Steam's {0} version (v{1}, {2}, {3}) came from Steam and every file was checked. ",
            Name(check.Build!.Branch), version, check.Tested ? Loc.T("tested") : Loc.T("untested"), Gb(downloadBytes))
        + (backup == null ? "" : Loc.T("Your saves were copied to a backup first. "))
        + Loc.T("Next the app prepares it for this {0}, once.", device));

    /// <summary>The result the player sees when a download stopped or never started; <paramref name="why"/> says which and what to do.</summary>
    public static Notice NotDownloaded(string why) => Notice.Failure(Loc.T("Not downloaded"), why);

    public static Notice DeletedNotice => DeletedNoticeFor();

    public static Notice DeletedNoticeFor(string device = "iPhone") => Notice.Success(Loc.T("Game deleted"), DeletedOn(device));

    /// <summary>The saves could not be copied, so nothing was deleted and the switch did not start.</summary>
    public static string BackupFailed(Exception error) =>
        Loc.T("Your saves could not be copied to a backup ({0}), so nothing was downloaded or deleted.\nFree up some space and try again.", error.GetType().Name);

    /// <summary>While an untested build's code is fetched and checked, before the choice or the confirmation.</summary>
    public static string CheckingCode(string name, long codeBytes) =>
        Loc.T("Checking Steam's {0} version with this app.\nOnly its code comes first ({1}), to see that it runs before the whole game is downloaded.", name, Mb(codeBytes));

    public static string Progress(int percent, long doneBytes, long totalBytes) =>
        Loc.T("Downloading the game: {0}%, {1} of {2}.\nIf you leave this app, it carries on from here when you come back.", percent, Gb(doneBytes), Gb(totalBytes));

    /// <summary>Why a download stopped. <see cref="IOException"/> 28 is the system's "no space left on device".</summary>
    public static string Failure(Exception error, string device = "iPhone")
    {
        string rest = Loc.T("\nWhat it already fetched is kept. {0}", KeptOn(device));
        return error switch
        {
            IOException { HResult: 28 } => Loc.T("This {0} ran out of space, so the download stopped.", device) + rest,
            UnauthorizedAccessException => Loc.T("Steam refused the download ({0}).", error.Message),
            InvalidDataException => Loc.T("The downloaded game was not what this app expects ({0}).", error.Message),
            _ when IsNetwork(error) => Loc.T("The download stopped because Steam could not be reached. Check the connection and try again.") + rest,
            _ => Loc.T("Something went wrong and the download stopped ({0}). Try again.", error.GetType().Name) + rest,
        };
    }

    /// <summary>
    /// A failure of the connection itself: no route, a dropped socket or Steam connection, or a request that timed out. The player going back
    /// never reaches <see cref="Failure"/>, so a cancellation here is a timeout.
    /// </summary>
    private static bool IsNetwork(Exception error) =>
        error is HttpRequestException or TimeoutException or System.Net.Sockets.SocketException or OperationCanceledException or SteamKit2.AsyncJobFailedException;

    /// <summary>What the confirmation says about an untested build: checked before the download when it was, and what it plays without.</summary>
    public static string UntestedNote(GameVersionCheck check, string device = "iPhone") => !check.CodeChecked ? UntestedOn(device)
        : check.Skipped is { Count: > 0 } skipped
            ? Loc.T("This build has not been tested with this app, but its code was checked first: it runs, and plays without: {0}.", string.Join("; ", skipped))
            : UntestedChecked;

    /// <summary>The built-in mods the game would start without on this build, each with why, or null when it fits them all.</summary>
    public static string? LeftOutNote(GameVersionCheck check) => check.LeftOut is { Count: > 0 } mods
        ? string.Join("\n", mods.Select(mod => Loc.T("{0} does not fit this build, so the game would start without it: {1}.", mod.Name, mod.Reason)))
        : null;

    private static string CannotRun(GameVersionCheck check, string name) =>
        Loc.T("Steam's {0} version ({1}) cannot run with this app: {2}.", name, Describe(check), check.Reason ?? "");

    private static string Short(GameVersionCheck check, string name, string device) => check.Problem switch
    {
        GameVersionProblem.NotEnoughSpace => Loc.T("The {0} version needs {1} free and this {2} has {3}.", name, Gb(check.RequiredBytes), device, Gb(check.AvailableBytes)),
        GameVersionProblem.CannotRun => CannotRun(check, name),
        _ => Loc.T("Steam has no {0} version for this account.", name),
    };
}