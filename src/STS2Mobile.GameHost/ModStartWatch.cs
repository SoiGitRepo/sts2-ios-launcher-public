using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using Godot;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using STS2Mobile.Platform;

namespace STS2Mobile.GameHost;

/// <summary>
/// Keeps <see cref="ModStartRecord"/> for a start with mods on, for the launcher's Mods screen and its offer to play without
/// mods. The record is written again as each mod finishes, as a mod's code is about to run, and as a patch is refused, so a
/// start that stops part way still says how far it got.
/// </summary>
internal static class ModStartWatch
{
    private const int LongestReason = 400;
    private static readonly object Lock = new();
    private static readonly Dictionary<string, ModStartResult> Finished = new(StringComparer.Ordinal);
    private static readonly Dictionary<string, List<FailedPatch>> Refused = new(StringComparer.Ordinal);
    private static readonly Dictionary<string, SortedSet<string>> SteamCalls = new(StringComparer.Ordinal);
    private static string? _launcherFolder;
    private static string? _lastError;
    private static DateTimeOffset _started;
    private static bool _reachedMenu;

    public static void Begin(string launcherFolder)
    {
        _launcherFolder = launcherFolder;
        _started = DateTimeOffset.UtcNow;
        ModManager.OnModDetected += Detected;
        Log.LogCallback += Logged;
        Write();
    }

    public static void MainMenuReached()
    {
        if (_launcherFolder == null) return;
        Log.LogCallback -= Logged;
        lock (Lock) _reachedMenu = true;
        Write();
        GD.Print("Mod start: the main menu was reached with mods on.");
    }

    /// <summary>An assembly from the mods folder loaded: its code may run next, so the record names it if the start stops there.</summary>
    public static void AssemblyLoaded() => Write();

    public static void PatchRefused(MethodBase method, string reason)
    {
        if (_launcherFolder == null) return;
        string name = $"{method.DeclaringType?.FullName}.{method.Name}";
        string? id = ModOnStack() ?? Loading();
        if (id == null)
        {
            GD.Print($"Mod start: a refused patch on {name} belongs to no mod the app can find.");
            return;
        }
        lock (Lock)
        {
            if (!Refused.TryGetValue(id, out var list)) Refused[id] = list = [];
            list.Add(new FailedPatch(name, reason));
        }
        Write();
    }

    private static void Detected(Mod mod)
    {
        string id = mod.manifest?.id ?? Path.GetFileName(mod.path);
        string name = mod.manifest?.name is { Length: > 0 } given ? given : id;
        lock (Lock)
        {
            Finished[id] = mod.state switch
            {
                ModLoadState.Loaded when mod.errors == null => new ModStartResult(id, name, ModStartState.Loaded),
                ModLoadState.Loaded or ModLoadState.Failed => new ModStartResult(id, name, ModStartState.Failed,
                    _lastError ?? string.Join(", ", mod.errors?.Select(error => error.LocEntryKey) ?? [])),
                _ => new ModStartResult(id, name, ModStartState.Skipped, $"the game's loader left it {mod.state}."),
            };
            _lastError = null;
        }
        Write();
    }

    /// <summary><see cref="SteamCallWatch"/> found a mod sending a Steam message through the game's connection outside the lobby API.</summary>
    public static void SteamCallMade(string id, string call)
    {
        if (_launcherFolder == null) return;
        lock (Lock)
        {
            if (!SteamCalls.TryGetValue(id, out var calls)) SteamCalls[id] = calls = new(StringComparer.Ordinal);
            if (!calls.Add(call)) return;
        }
        GD.Print($"Steam: mod {id} sent {call} through the app's Steam connection, outside the lobby API.");
        Write();
    }

    /// <summary>The game logs why it fails a mod just before it says it is done with it, so the last error since the mod before is the reason.</summary>
    private static void Logged(LogLevel level, string text, int skipFrames)
    {
        if (level != LogLevel.Error || ModManager.State != ModManagerState.None) return;
        lock (Lock) _lastError = Reason(text);
    }

    /// <summary>The first line, and the innermost exception's first line when a wrapping one hides it.</summary>
    private static string Reason(string text)
    {
        string[] lines = text.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        string reason = lines.Length == 0 ? text : lines[0];
        if (lines.LastOrDefault(line => line.StartsWith("--->", StringComparison.Ordinal)) is { } inner) reason += " " + inner;
        return reason.Length <= LongestReason ? reason : reason[..LongestReason] + "...";
    }

    /// <summary>The mod whose code asked for the patch, found by the first caller loaded from the mods folder.</summary>
    private static string? ModOnStack()
    {
        foreach (var frame in new StackTrace().GetFrames())
            if (frame.GetMethod()?.Module.Assembly is { IsDynamic: false, Location: { Length: > 0 } file } && BuiltInMods.ModOfFile(file) is { } id)
                return id;
        return null;
    }

    /// <summary>The mod the game's loader is loading: the first it has not finished, while it loads mods.</summary>
    private static string? Loading()
    {
        if (ModManager.State != ModManagerState.None) return null;
        lock (Lock)
            return ModManager.Mods.Select(mod => mod.manifest?.id).FirstOrDefault(id => id != null && !Finished.ContainsKey(id));
    }

    private static void Write()
    {
        if (_launcherFolder == null) return;
        try
        {
            ModStartRecord record;
            lock (Lock)
                record = new ModStartRecord(_started, _reachedMenu, ModManager.Mods.Where(mod => mod.manifest?.id != null).Select(mod =>
                {
                    string id = mod.manifest!.id!;
                    var result = Finished.TryGetValue(id, out var finished) ? finished
                        : new ModStartResult(id, mod.manifest.name is { Length: > 0 } name ? name : id, ModStartState.NotReached);
                    if (Refused.TryGetValue(id, out var patches)) result = result with { FailedPatches = patches.ToArray() };
                    if (SteamCalls.TryGetValue(id, out var calls)) result = result with { SteamCalls = calls.ToArray() };
                    return result;
                }).ToArray(), STS2Mobile.ModApi.Multiplayer.Lobbies != null);
            record.Write(_launcherFolder);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            GD.PushWarning("Mod start record not written: " + error.Message);
        }
    }
}
