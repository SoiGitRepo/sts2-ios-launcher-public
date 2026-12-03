using System.Net.Http;
using SteamKit2;
using STS2Mobile.Platform;
using STS2Mobile.Steam.Auth;
using STS2Mobile.Steam.Connection;

namespace STS2Mobile.Launcher;

/// <summary>
/// Translates Steam Cloud transfer and listing exceptions into clear, actionable messages for players
/// without exposing signed URL paths or tokens.
/// </summary>
public static class CloudDiagnostics
{
    public static string Describe(Exception error, string operation, string device = "iPhone")
    {
        if (error is SteamTokenUnavailableException token)
            return token.InnerException == null
                ? Loc.T("The Steam sign-in on this {0} can no longer be read. Sign in again under Steam account.", device)
                : Loc.T("Steam Cloud was not used because the stored sign-in was not unlocked. Try again and complete Face ID or passcode verification.");
        if (error is SteamLoginFailedException login)
            return SignInFailure.Describe(login, device);
        if (error is CloudRequestException cloud)
            return cloud.Result switch
            {
                EResult.LimitExceeded or EResult.DiskFull => Loc.T("Your Steam Cloud storage quota for Slay the Spire 2 is full."),
                EResult.AccessDenied or EResult.NotLoggedOn or EResult.InvalidLoginAuthCode =>
                    Loc.T("Steam refused the Cloud request ({0}). Sign in again under Steam account.", cloud.Result),
                EResult.TooManyPending or EResult.Busy or EResult.ServiceUnavailable or EResult.TryAnotherCM or EResult.RateLimitExceeded =>
                    Loc.T("Steam Cloud is busy right now ({0}). Wait a moment and try again.", cloud.Result),
                EResult.RemoteFileConflict =>
                    Loc.T("Steam Cloud reported a file conflict. Try Get from Steam Cloud first, or wait for your other device to finish syncing."),
                EResult.FileNotFound =>
                    Loc.T("A file listed by Steam Cloud is no longer there. Try again to refresh the list."),
                _ => Loc.T("Steam Cloud refused the {0} ({1}: {2}). Try again.", operation, cloud.Method, cloud.Result),
            };
        if (error is HttpRequestException http)
            return http.StatusCode switch
            {
                System.Net.HttpStatusCode.Forbidden =>
                    Loc.T("Steam Cloud storage refused the {0} (HTTP 403). The signed transfer link may have expired; try again.", operation),
                System.Net.HttpStatusCode.NotFound =>
                    Loc.T("A file was not found on Steam Cloud storage (HTTP 404). Try again to refresh the list."),
                System.Net.HttpStatusCode.TooManyRequests or System.Net.HttpStatusCode.ServiceUnavailable or System.Net.HttpStatusCode.BadGateway or System.Net.HttpStatusCode.GatewayTimeout =>
                    Loc.T("Steam Cloud storage is temporarily unavailable (HTTP {0}). Wait a moment and try again.", (int)http.StatusCode!),
                { } status =>
                    Loc.T("Steam Cloud storage returned HTTP {0} during the {1}. Try again.", (int)status, operation),
                _ => Loc.T("Could not reach Steam Cloud storage during the {0}. Check your internet connection and try again.", operation),
            };
        if (error is TimeoutException)
            return Loc.T("Steam Cloud took too long to respond during the {0}. Check your connection and try again.", operation);
        if (error is NotSupportedException unsupported)
            return unsupported.Message;
        if (error is FileNotFoundException missing)
            return missing.Message + Loc.T(" Try again to refresh the list.");
        if (error is InvalidDataException invalid)
            return invalid.Message + Loc.T(" Try again.");
        if (error is IOException { HResult: 28 })
            return Loc.T("This {0} ran out of storage space. Free up space and try again.", device);
        return Loc.T("The Steam Cloud {0} failed ({1}). Check your connection and try again.", operation, error.GetType().Name);
    }
}