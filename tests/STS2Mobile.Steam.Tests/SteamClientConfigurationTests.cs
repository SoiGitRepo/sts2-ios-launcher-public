using SteamKit2;
using STS2Mobile.Steam.Connection;

namespace STS2Mobile.Steam.Tests;

public class SteamClientConfigurationTests
{
    [Fact]
    public void HasNoRawTcpOrUdpFallback() =>
        Assert.Equal(ProtocolTypes.WebSocket, SteamClientConfiguration.Create().ProtocolTypes);
}