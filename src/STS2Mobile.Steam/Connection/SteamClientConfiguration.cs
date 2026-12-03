using SteamKit2;

namespace STS2Mobile.Steam.Connection;

public static class SteamClientConfiguration
{
    /// <summary>WebSocket connections to Steam's servers. No destination is restricted.</summary>
    public static SteamConfiguration Create() => SteamConfiguration.Create(builder => builder
        .WithProtocolTypes(ProtocolTypes.WebSocket));
}