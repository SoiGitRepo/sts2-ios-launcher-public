using System.Net;
using SteamKit2;
using STS2Mobile.Launcher;
using STS2Mobile.Steam.Connection;

namespace STS2Mobile.Steam.Tests;

public sealed class CloudDiagnosticsTests
{
    [Fact]
    public void ExplainsHttpStatusAndSteamQuotaErrorsClearly()
    {
        Assert.Contains("403", CloudDiagnostics.Describe(new HttpRequestException("denied", null, HttpStatusCode.Forbidden), "upload"));
        Assert.Contains("503", CloudDiagnostics.Describe(new HttpRequestException("busy", null, HttpStatusCode.ServiceUnavailable), "download"));
        Assert.Contains("full", CloudDiagnostics.Describe(new CloudRequestException("ClientBeginFileUpload", EResult.LimitExceeded), "upload"));
        Assert.Contains("conflict", CloudDiagnostics.Describe(new CloudRequestException("ClientBeginFileUpload", EResult.RemoteFileConflict), "upload"));
        Assert.Contains("timed out", CloudDiagnostics.Describe(new TimeoutException("slow"), "download").Replace("took too long", "timed out"));
    }
}