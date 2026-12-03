using STS2Mobile.Platform;

namespace STS2Mobile.Launcher;

/// <summary>Where Unlock all stands on the Tools screen.</summary>
public enum UnlockAllState
{
    /// <summary>The player can queue it.</summary>
    Offered,
    /// <summary>Queued: the game applies it when it starts next.</summary>
    Queued,
    /// <summary>The game on this iPhone was prepared without what Unlock all needs.</summary>
    Unavailable,
}

/// <summary>
/// What the player reads on the Tools screen: storage breakdown, shader cache reset, Save backups shortcut,
/// Share game log, and Unlock all (the game's own <c>unlock all</c> console command, queued here and applied
/// when the game starts next). The labels are also what <c>STS2_AUTO_TAP</c> presses.
/// </summary>
public static class ToolsScreen
{
    public static string Heading => Loc.T("Tools");
    public static string UnlockLabel => Loc.T("Unlock all");
    public static string ConfirmLabel => Loc.T("Back up and unlock all");
    public static string KeepLabel => Loc.T("Cancel");
    public static string CancelQueuedLabel => Loc.T("Cancel Unlock all");
    public static string Working => Loc.T("Copying your saves to a backup...");
    public static string ClearShaderCacheLabel => Loc.T("Clear shader cache");
    public static string ClearShaderCacheWorking => Loc.T("Clearing shader cache...");
    public static string ShareGameLogLabel => Loc.T("Share game log");

    public static string ClearShaderCacheQuestionFor(string device = "iPhone") =>
        Loc.T("Clear the shader cache on this {0}?\nYour game files, saves, and mods stay untouched. The next time you open the app, it will re-warm effects (this takes a few minutes) so shaders compile cleanly without redownloading the game.", device);

    public static Notice ShaderCacheCleared(string freedSize) => Notice.Success(Loc.T("Shader cache cleared"),
        Loc.T("Freed {0}. Shaders will re-warm the next time you open the app. Your game files and saves stay untouched.", freedSize));

    public static Notice ShaderCacheClearFailed(Exception error) => Notice.Failure(Loc.T("Shader cache not cleared"),
        Loc.T("The shader cache could not be cleared ({0}). Try again.", error.GetType().Name));

    private static string What => Loc.T("Unlock all marks every card, relic, potion, monster, event and act as discovered, reveals every epoch on the timeline and opens every ascension, as the game's own unlock all command does. It changes the save profile the game opens with; with mods on, that is the game's separate saves for mods. Runs in progress are kept.");

    /// <summary>Send is the one way the unlocks reach another device's game.</summary>
    public static string CloudWarning => Loc.T("If you play on a computer too and want to keep its progress, do not press Send to Steam Cloud after this: Send would replace the saves in Steam Cloud with these.");

    public static string Question => Loc.T("Unlock everything when the game starts next?\nYour saves are copied to a backup on this iPhone first. The game cannot undo Unlock all, and your progress in Steam Cloud stays as it is unless you press Send.\n") + CloudWarning;

    public static string QuestionFor(string device = "iPhone") =>
        Loc.T("Unlock everything when the game starts next?\nYour saves are copied to a backup on this {0} first. The game cannot undo Unlock all, and your progress in Steam Cloud stays as it is unless you press Send.\n", device) + CloudWarning;

    public static string Status(UnlockAllState state, string device = "iPhone") => state switch
    {
        UnlockAllState.Queued => Loc.T("Unlock all is queued: the game applies it when it starts next, before its main menu. Your saves were backed up first. Cancel it here to play without it.\n") + CloudWarning,
        UnlockAllState.Unavailable => What + Loc.T("\nThe game version on this {0} does not have the unlock all command this app runs, so Unlock all is not offered.", device),
        _ => What + Loc.T("\nYour saves are copied to a backup on this {0} first.\n", device) + CloudWarning,
    };

    /// <summary>The home screen row's value.</summary>
    public static string RowValue(bool queued) => queued ? Loc.T("Unlock all queued") : "";

    public static Notice Queued(string? backup) => Notice.Success(Loc.T("Unlock all queued"),
        backup == null
            ? Loc.T("There were no saves to back up. Unlock all is applied when the game starts next.")
            : Loc.T("Your saves are backed up in {0}. Unlock all is applied when the game starts next.", Path.GetFileName(backup)));

    public static Notice NotQueued(Exception error) => Notice.Failure(Loc.T("Unlock all not queued"),
        Loc.T("Your saves could not be backed up, or Unlock all could not be noted for the next start ({0}). Nothing was changed.", error.GetType().Name));

    public static Notice Cancelled => Notice.Success(Loc.T("Unlock all cancelled"), Loc.T("The game starts without it. The backup of your saves is kept."));

    public static Notice NotCancelled => Notice.Failure(Loc.T("Unlock all still queued"), Loc.T("It could not be cancelled. Try again."));
}