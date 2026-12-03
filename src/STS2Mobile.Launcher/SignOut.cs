using STS2Mobile.Platform;

namespace STS2Mobile.Launcher;

/// <summary>How a sign-out ended.</summary>
/// <param name="Revoked">Steam confirmed that the sign-in's refresh token can never be used again.</param>
/// <param name="Forgotten">The sign-in is gone from this iPhone and does not come back at the next launch.</param>
public sealed record SignOutResult(bool Revoked, bool Forgotten);

/// <summary>
/// What the player reads about signing out on the Steam account screen. Signing out ends the sign-in on Steam's side too, and the game
/// and saves stay; the labels are also what <c>STS2_AUTO_TAP</c> presses.
/// </summary>
public static class SignOut
{
    public static string Heading => Loc.T("Steam account");
    public static string ButtonLabel => Loc.T("Sign out");
    public static string ConfirmLabel => Loc.T("Sign out of Steam");
    public static string CancelLabel => Loc.T("Cancel");
    public static string Working => Loc.T("Signing out of Steam...");
    public static string Question => Loc.T("Sign out of Steam on this iPhone?\nThe game and your saves stay on this iPhone. To play again, you sign in again.");

    public static string QuestionFor(string device = "iPhone") =>
        Loc.T("Sign out of Steam on this {0}?\nThe game and your saves stay on this {0}. To play again, you sign in again.", device);

    public static Notice Result(SignOutResult result, string device = "iPhone")
    {
        string kept = Loc.T("The game and your saves are still on this {0}.", device);
        return result switch
        {
            { Forgotten: false, Revoked: true } => Notice.Failure(Loc.T("Sign-in not deleted"),
                Loc.T("Steam has ended this {0}'s sign-in, so it no longer works, but it could not be deleted from this {0}. Sign in again to play. ", device) + kept),
            { Forgotten: false } => Notice.Failure(Loc.T("Not signed out"),
                Loc.T("The sign-in could not be deleted from this {0}, so it may come back when the app opens again. Try Sign out again. ", device) + kept),
            { Revoked: true } => Notice.Success(Loc.T("Signed out"),
                Loc.T("This {0} is signed out of Steam, and Steam has ended its sign-in. Sign in again to play. ", device) + kept),
            _ => Notice.Failure(Loc.T("Signed out on this {0} only", device),
                Loc.T("This {0} is signed out, but Steam could not be told to end the sign-in. It may still be listed under Authorized Devices in your Steam account's settings, where you can remove it. ", device) + kept),
        };
    }
}