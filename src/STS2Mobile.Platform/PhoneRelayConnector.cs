using System.Collections.Generic;
using STS2Mobile.ModApi;

namespace STS2Mobile.Platform;

public sealed class PhoneRelayConnector : IRelayTransport
{
    private readonly string _host;
    private PhoneRelayConnector(string host) => _host = host;

    /// <summary>Gives each mod whose code runs in this start the relay the player approved for it. Call it once the imported mods are published.</summary>
    public static void Register(string inputsDirectory) => Register(inputsDirectory, RelayPermissions.Device);

    internal static void Register(string inputsDirectory, IRelayPermissions permissions)
    {
        var approved = new Dictionary<string, IRelayTransport>(StringComparer.Ordinal);
        foreach (string id in BuiltInMods.CodeModIds)
            if (RelaySettings.ApprovedHost(inputsDirectory, id, permissions) is { } host)
                approved.Add(id, new PhoneRelayConnector(host));
        Multiplayer.ResolveRelay = assembly => BuiltInMods.CodeModOf(assembly) is { } id && approved.TryGetValue(id, out var relay) ? relay : null;
    }

    public IRelaySocket Open(string region, IRelayListener listener) =>
        new Socket(RelayConnection.Open(_host, region, listener.Opened, listener.Received, listener.Closed));

    private sealed class Socket(RelayConnection connection) : IRelaySocket
    {
        public void Send(byte[] message) => connection.Send(message);

        public void Dispose() => connection.Dispose();
    }
}