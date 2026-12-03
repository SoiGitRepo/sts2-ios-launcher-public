using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace STS2Mobile.Platform;

/// <summary>Skipped: the game's loader passed over the mod without failing it, for example as turned off in the game's own settings.</summary>
public enum ModStartState { Loaded, Failed, Skipped, NotReached }

/// <summary>A patch that could not apply: the patched method, and why.</summary>
public sealed record FailedPatch(string Method, string Reason);

/// <param name="Reason">Why the game's loader failed the mod, in the game's words when it logged them.</param>
/// <param name="SteamCalls">Steam messages the mod's code sent through the game's Steam connection outside the lobby API (<see cref="SteamCallWatch"/>).</param>
public sealed record ModStartResult(string Id, string Name, ModStartState State, string? Reason = null, IReadOnlyList<FailedPatch>? FailedPatches = null,
    IReadOnlyList<string>? SteamCalls = null)
{
    public IReadOnlyList<FailedPatch> FailedPatches { get; init; } = FailedPatches ?? [];
    public IReadOnlyList<string> SteamCalls { get; init; } = SteamCalls ?? [];
}

/// <summary>What the last start with mods did with a mod, as the Mods screen says it.</summary>
public sealed record ModStartLine(string Text, bool Problem);

/// <summary>
/// What the game's loader did with each mod at the last start with mods on, in its load order, and whether that start reached
/// the main menu. The game rewrites it as each mod loads, so a start that stops part way still names what it reached.
/// </summary>
/// <param name="SteamMultiplayer">The start had Steam lobbies for mods: false in a launch with code mods whose player did not choose them.</param>
public sealed record ModStartRecord(DateTimeOffset Started, bool ReachedMenu, IReadOnlyList<ModStartResult> Mods,
    bool SteamMultiplayer = true)
{
    public const string FileName = "last-mod-start.json";
    private const int MostPatchesNamed = 3;
    private const int MostSteamCallsNamed = 5;

    /// <summary>The mod that was loading when a start stopped before the main menu: the first the loader had not finished.</summary>
    public string? StoppedIn => ReachedMenu ? null : Mods.FirstOrDefault(mod => mod.State == ModStartState.NotReached)?.Id;

    /// <summary>Why the launcher offers a start without mods, or null when the last start with mods reached the main menu.</summary>
    public string? StopSummary =>
        ReachedMenu ? null
        : StoppedIn is { } id ? Loc.T("The last start with mods stopped before the main menu, while {0} was loading.", NameOf(id))
        : Mods.Count == 0 ? Loc.T("The last start with mods stopped before the main menu, before any mod loaded.")
        : Loc.T("The last start with mods stopped before the main menu, after every mod had loaded.");

    /// <summary>The line for one mod, or null when the last start did not include it.</summary>
    public ModStartLine? Line(string id)
    {
        if (Mods.FirstOrDefault(mod => mod.Id == id) is not { } mod) return null;
        ModStartLine line = mod.State switch
        {
            ModStartState.Failed => new(Loc.T("Failed at the last start: {0}{1}", mod.Reason ?? Loc.T("the game's loader gave no reason."),
                SteamMultiplayer ? "" : Loc.T(" That start had no Steam multiplayer: if this mod uses Steam lobbies, turn on Steam multiplayer before Play.")), true),
            ModStartState.Skipped => new(Loc.T("Not loaded at the last start: {0}", mod.Reason ?? ""), true),
            ModStartState.NotReached => new(StoppedIn == id ? Loc.T("The last start stopped while this mod was loading.") : Loc.T("The last start stopped before this mod loaded."), true),
            _ when mod.FailedPatches.Count > 0 => new(FailedPatchesText(mod.FailedPatches), true),
            _ => new(Loc.T("Loaded at the last start."), false),
        };
        if (mod.SteamCalls.Count > 0)
            line = new(Loc.T("{0} {1}", line.Text, SteamCallsText(mod.SteamCalls)), true);
        return line;
    }

    private static string SteamCallsText(IReadOnlyList<string> calls)
    {
        string named = string.Join(", ", calls.Take(MostSteamCallsNamed));
        string more = calls.Count > MostSteamCallsNamed ? Loc.T(" and {0} more", calls.Count - MostSteamCallsNamed) : "";
        return Loc.T("It sent requests to Steam as you, outside the app's lobbies: {0}{1}.", named, more);
    }

    private string NameOf(string id) => Mods.First(mod => mod.Id == id).Name;

    private static string FailedPatchesText(IReadOnlyList<FailedPatch> patches)
    {
        var named = patches.Take(MostPatchesNamed).Select(patch => patch.Reason.Contains(patch.Method, StringComparison.Ordinal) ? patch.Reason : $"{patch.Method}: {patch.Reason}");
        string more = patches.Count > MostPatchesNamed ? Loc.T(" And {0} more.", patches.Count - MostPatchesNamed) : "";
        return Loc.T("Loaded at the last start, but {0} {1} could not apply: {2}{3}", patches.Count, patches.Count == 1 ? Loc.T("patch") : Loc.T("patches"), string.Join(" ", named), more);
    }

    /// <summary>Null when there is no record or it cannot be read: only the game writes it, always whole.</summary>
    public static ModStartRecord? Read(string launcherFolder)
    {
        string path = Path.Combine(launcherFolder, FileName);
        try
        {
            if (!File.Exists(path)) return null;
            using var document = JsonDocument.Parse(File.ReadAllText(path));
            var root = document.RootElement;
            var mods = root.GetProperty("mods").EnumerateArray().Select(mod => new ModStartResult(
                mod.GetProperty("id").GetString()!, mod.GetProperty("name").GetString()!,
                Enum.Parse<ModStartState>(mod.GetProperty("state").GetString()!),
                mod.TryGetProperty("reason", out var reason) ? reason.GetString() : null,
                mod.GetProperty("failedPatches").EnumerateArray()
                    .Select(patch => new FailedPatch(patch.GetProperty("method").GetString()!, patch.GetProperty("reason").GetString()!)).ToArray(),
                mod.TryGetProperty("steamCalls", out var calls) ? calls.EnumerateArray().Select(call => call.GetString()!).ToArray() : null)).ToArray();
            return new(DateTimeOffset.Parse(root.GetProperty("started").GetString()!, CultureInfo.InvariantCulture), root.GetProperty("reachedMenu").GetBoolean(), mods,
                !root.TryGetProperty("steamMultiplayer", out var multiplayer) || multiplayer.GetBoolean());
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException
            or KeyNotFoundException or ArgumentException or FormatException)
        {
            return null;
        }
    }

    public void Write(string launcherFolder)
    {
        Directory.CreateDirectory(launcherFolder);
        string path = Path.Combine(launcherFolder, FileName), partial = path + ".partial";
        var document = new JsonObject
        {
            ["started"] = Started.ToString("O", CultureInfo.InvariantCulture),
            ["reachedMenu"] = ReachedMenu,
            ["mods"] = new JsonArray(Mods.Select(mod => (JsonNode)new JsonObject
            {
                ["id"] = mod.Id,
                ["name"] = mod.Name,
                ["state"] = mod.State.ToString(),
                ["reason"] = mod.Reason,
                ["failedPatches"] = new JsonArray(mod.FailedPatches.Select(patch => (JsonNode)new JsonObject
                {
                    ["method"] = patch.Method,
                    ["reason"] = patch.Reason,
                }).ToArray()),
                ["steamCalls"] = new JsonArray(mod.SteamCalls.Select(call => (JsonNode)call).ToArray()),
            }).ToArray()),
            ["steamMultiplayer"] = SteamMultiplayer,
        };
        File.WriteAllText(partial, document.ToJsonString(new JsonSerializerOptions { WriteIndented = true }) + "\n");
        File.Move(partial, path, overwrite: true);
    }
}
