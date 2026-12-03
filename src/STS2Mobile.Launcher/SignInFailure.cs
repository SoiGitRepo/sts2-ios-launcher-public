using System.Net.Http;
using SteamKit2;
using SteamKit2.Authentication;
using STS2Mobile.Platform;
using STS2Mobile.Steam.Auth;
using STS2Mobile.Steam.Connection;

namespace STS2Mobile.Launcher;

/// <summary>Turns a sign-in failure into one sentence the player can act on. Details stay in the log.</summary>
public static class SignInFailure
{
    public static string Describe(Exception error, string device = "iPhone") => error switch
    {
        AuthenticationException { Result: EResult.InvalidPassword } => Loc.T("Steam did not accept that account name or password."),
        AuthenticationException { Result: EResult.RateLimitExceeded or EResult.AccountLoginDeniedThrottle } =>
            Loc.T("Steam is limiting sign-in attempts for now. Wait a while before trying again."),
        AuthenticationException { Result: EResult.Expired or EResult.FileNotFound } => Loc.T("That sign-in request expired. Start again."),
        AuthenticationException { Result: EResult.AccessDenied } => Loc.T("The sign-in was declined in the Steam app."),
        AuthenticationException rejected => Loc.T("Steam refused the sign-in ({0}).", rejected.Result),
        SteamLoginFailedException { Result: var result } when SteamLoginSession.IsServerBusy(result) =>
            Loc.T("Steam is busy right now. Try again in a moment."),
        SteamLoginFailedException { Result: EResult.RateLimitExceeded or EResult.AccountLoginDeniedThrottle } =>
            Loc.T("Steam is limiting sign-in attempts for now. Wait a while before trying again."),
        SteamLoginFailedException refused => Loc.T("Steam no longer accepts the sign-in stored on this {0} ({1}). Sign in again.", device, refused.Result),
        SteamTokenUnavailableException { InnerException: null } => Loc.T("The Steam sign-in on this {0} can no longer be read. Sign in again.", device),
        SteamTokenUnavailableException => Loc.T("Steam was not used because the sign-in on this {0} was not unlocked. Try again, and use Face ID or your passcode when asked.", device),
        UnauthorizedAccessException => Loc.T("This Steam account does not own Slay the Spire 2. Sign in with an account that does."),
        TimeoutException or HttpRequestException => Loc.T("Steam could not be reached. Check the connection and try again."),
        _ => Loc.T("Sign-in could not continue ({0}). Try again.", error.GetType().Name),
    };

    /// <summary>The game itself failed to start after a good sign-in: not the sign-in's fault, so it does not say so.</summary>
    public static string DescribeGameStart(Exception error) =>
        Loc.T("The game could not start ({0}). Your saves are unchanged. Press Play to try again.", error.GetType().Name);
}