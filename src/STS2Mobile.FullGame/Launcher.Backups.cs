using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using STS2Mobile.Launcher;
using STS2Mobile.Platform;

namespace STS2Mobile.FullGame;

/// <summary>
/// In-app Save Backups viewer, manual backups, validated zip save export/import, safe restore
/// (always creates a safety backup first), and backup deletion. Reachable from both Cloud saves and Tools.
/// </summary>
public partial class Launcher
{
    private bool _onBackups;
    private bool _savePicking;
    private bool _saveImporting;
    private BackupsOrigin _backupsOrigin = BackupsOrigin.CloudSaves;
    private IReadOnlyList<SaveBackupEntry> _backupsList = [];
    private SaveBackupEntry? _selectedBackup;

    private void WireBackups()
    {
        _view.BackupsRequested += origin =>
        {
            _backupsOrigin = origin;
            _view.SetNotice(null);
            OpenBackupsAsync().FireAndForget("Save backups");
        };
        _view.BackupNowRequested += () => RunAsync(null, "", _ => Task.CompletedTask, CreateManualBackupAsync).FireAndForget("Manual backup");
        _view.SaveExportRequested += () => RunAsync(null, "", _ => Task.CompletedTask, ExportSavesAsync).FireAndForget("Export saves");
        _view.SaveImportRequested += PickSavesArchive;
        _view.BackupSelected += SelectBackup;
        _view.BackupRestoreRequested += () => RunAsync(null, "", _ => Task.CompletedTask, RestoreSelectedBackupAsync).FireAndForget("Restore backup");
        _view.BackupDeleteRequested += () => RunAsync(null, "", _ => Task.CompletedTask, DeleteSelectedBackupAsync).FireAndForget("Delete backup");
    }

    private bool BackupsBack()
    {
        if (!_onBackups) return false;
        _view.SetNotice(null);
        if (_selectedBackup != null)
        {
            _selectedBackup = null;
            _view.ShowBackups(_backupsList, ShareSheet.Available, FilesPicker.Available);
            return true;
        }
        _onBackups = false;
        if (_backupsOrigin == BackupsOrigin.CloudSaves) OpenCloudSavesAsync().FireAndForget("Cloud saves");
        else OpenToolsAsync().FireAndForget("Tools");
        return true;
    }

    private async Task OpenBackupsAsync(bool preserveNotice = false)
    {
        int generation = ++_screenGeneration;
        string userRoot = ProjectSettings.GlobalizePath("user://");
        string? account = TryAccountId();
        if (account == null)
        {
            EnterSubScreen(onBackups: true);
            _selectedBackup = null;
            if (!preserveNotice) _view.SetNotice(null);
            _backupsList = [];
            _view.ShowBackups(_backupsList, ShareSheet.Available, FilesPicker.Available);
            return;
        }
        IReadOnlyList<SaveBackupEntry> backups;
        Notice? failure = null;
        try
        {
            backups = await Task.Run(() => new SaveBackupStore(userRoot).List(account));
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            GD.PushError("Could not read save backups: " + error.Message);
            backups = [];
            failure = Notice.Failure("Backups unavailable", "Local save backups could not be listed (" + error.GetType().Name + ").");
        }
        if (generation != _screenGeneration || _gameStarted) return;
        EnterSubScreen(onBackups: true);
        _selectedBackup = null;
        _backupsList = backups;
        if (failure != null) _view.SetNotice(failure);
        else if (!preserveNotice) _view.SetNotice(null);
        _view.ShowBackups(_backupsList, ShareSheet.Available, FilesPicker.Available);
    }

    private async Task CreateManualBackupAsync(CancellationToken attempt)
    {
        string? account = TryAccountId();
        if (account == null)
        {
            _view.SetNotice(Notice.Failure("Cannot back up saves", "Sign in to Steam first so the app knows which account's saves to back up."));
            await OpenBackupsAsync(preserveNotice: true);
            return;
        }
        _view.ShowWorking("Backing up your saves...");
        string userRoot = ProjectSettings.GlobalizePath("user://");
        try
        {
            var entry = await Task.Run(() => new SaveBackupStore(userRoot).CreateManualBackup(account, DateTime.UtcNow), attempt);
            if (entry == null)
            {
                _view.SetNotice(Notice.Failure("No saves to back up", Loc.T("There are no saves for this account on this {0} yet.", LauncherTheme.DeviceNoun())));
            }
            else
            {
                GD.Print($"Manual save backup created: {entry.Id} ({entry.Files} files, {entry.TotalBytes} bytes).");
                _view.SetNotice(Notice.Success("Backup created",
                    Loc.T("Saved {0} {1} ({2} {3}).", entry.Files, entry.Files == 1 ? Loc.T("file") : Loc.T("files"), entry.Profiles, entry.Profiles == 1 ? Loc.T("profile") : Loc.T("profiles"))));
            }
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            GD.PushError("Manual save backup failed: " + error);
            _view.SetNotice(Notice.Failure("Backup failed", Loc.T("Could not create a backup ({0}).", error.GetType().Name)));
        }
        await OpenBackupsAsync(preserveNotice: true);
    }

    private async Task ExportSavesAsync(CancellationToken attempt)
    {
        string? account = TryAccountId();
        if (account == null)
        {
            _view.SetNotice(Notice.Failure("Cannot export saves", "Sign in to Steam first so the app knows which account's saves to export."));
            await OpenBackupsAsync(preserveNotice: true);
            return;
        }
        _view.ShowWorking("Preparing saves archive...");
        string userRoot = ProjectSettings.GlobalizePath("user://");
        string outputFolder = Path.Combine(Path.GetTempPath(), "shared-saves");
        try
        {
            var result = await Task.Run(() => SaveArchive.Export(userRoot, account, outputFolder, DateTime.UtcNow), attempt);
            if (result == null)
            {
                _view.SetNotice(Notice.Failure("No saves to export", Loc.T("There are no saves for this account on this {0} yet.", LauncherTheme.DeviceNoun())));
            }
            else
            {
                bool shown = ShareSheet.Open(result.ArchivePath);
                GD.Print($"Save archive exported: {Path.GetFileName(result.ArchivePath)} ({result.Files} files, {result.ArchiveBytes} bytes); share sheet opened: {shown}.");
                _view.SetNotice(shown
                    ? Notice.Success("Export ready", Loc.T("Opened the share sheet for {0} ({1} {2}).", Path.GetFileName(result.ArchivePath), result.Files, result.Files == 1 ? Loc.T("file") : Loc.T("files")))
                    : Notice.Failure("Saves not shared", "The share sheet could not be shown. Try again."));
            }
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            GD.PushError("Save export failed: " + error);
            _view.SetNotice(Notice.Failure("Export failed", Loc.T("Could not export saves ({0}).", error.GetType().Name)));
        }
        await OpenBackupsAsync(preserveNotice: true);
    }

    private void PickSavesArchive()
    {
        if (_savePicking || _saveImporting || _modPicking || _modInstalling || _attempt != null) return;
        _view.SetNotice(null);
        if (TryAccountId() == null)
        {
            _view.SetNotice(Notice.Failure("Cannot import saves", "Sign in to Steam first so the app knows which account to import saves into."));
            return;
        }
        if (!FilesPicker.Open())
        {
            _view.SetNotice(Notice.Failure("Import not started", "The Files picker could not be opened. Try again."));
            return;
        }
        _savePicking = true;
    }

    private async Task ImportSavesAsync(string archivePath, CancellationToken attempt)
    {
        _saveImporting = true;
        try
        {
            string? account = TryAccountId();
            if (account == null)
            {
                _view.SetNotice(Notice.Failure("Cannot import saves", "Sign in to Steam first so the app knows which account to import saves into."));
                await OpenBackupsAsync(preserveNotice: true);
                return;
            }

            _view.ShowWorking("Checking the saves archive...");
            SaveArchiveInspection inspection;
            try
            {
                inspection = await Task.Run(() => SaveArchive.Inspect(archivePath), attempt);
            }
            catch (Exception error) when (error is InvalidDataException or IOException or UnauthorizedAccessException)
            {
                GD.Print("Save archive refused: ", error.Message);
                _view.SetNotice(Notice.Failure("Saves not imported", error.Message + Loc.T(" Your current saves were left unchanged.")));
                await OpenBackupsAsync(preserveNotice: true);
                return;
            }

            string accountNote = inspection.ArchiveAccount != null && inspection.ArchiveAccount != account
                ? Loc.T("\nThis zip came from a different Steam account folder and will be imported into your current account.")
                : "";
            string question = Loc.T("Import saves from this zip?\n")
                + Loc.T("{0} {1}, {2} {3}, {4} finished runs ({5}){6}.{7}\nYour current saves are automatically backed up first so you can undo this at any time. Your device settings stay unchanged.",
                    inspection.Files, inspection.Files == 1 ? Loc.T("file") : Loc.T("files"),
                    inspection.Profiles, inspection.Profiles == 1 ? Loc.T("profile") : Loc.T("profiles"),
                    inspection.FinishedRuns, AppStorage.FormatBytes(inspection.UncompressedBytes),
                    inspection.HasModded ? Loc.T(", including modded saves") : "", accountNote);

            if (!await AskBackupConfirmAsync(question, "Import saves", attempt))
            {
                await OpenBackupsAsync();
                return;
            }

            _view.ShowWorking("Backing up current saves and importing...");
            string userRoot = ProjectSettings.GlobalizePath("user://");
            try
            {
                var result = await Task.Run(() => SaveArchive.Import(userRoot, account, archivePath, DateTime.UtcNow), attempt);
                GD.Print($"Save archive imported: {result.FilesImported} files; safety backup {result.SafetyBackupId ?? "none"}.");
                string safety = result.SafetyBackupId != null ? Loc.T(" Your previous saves were saved as a new backup.") : "";
                _view.SetNotice(Notice.Success("Saves imported",
                    Loc.T("Imported {0} {1}.{2}", result.FilesImported, result.FilesImported == 1 ? Loc.T("file") : Loc.T("files"), safety)));
            }
            catch (Exception error) when (error is not OperationCanceledException)
            {
                GD.PushError("Save archive import failed: " + error);
                _view.SetNotice(Notice.Failure("Import failed",
                    Loc.T("The saves archive could not be imported ({0}). Your current saves were left unchanged.", error.GetType().Name)));
            }
            await OpenBackupsAsync(preserveNotice: true);
        }
        finally
        {
            _saveImporting = false;
            if (PickedModImport.Discard(archivePath) is { } why) GD.PushWarning("Picked save archive copy not removed: " + why);
        }
    }

    private void SelectBackup(string id)
    {
        _view.SetNotice(null);
        _selectedBackup = _backupsList.FirstOrDefault(entry => entry.Id == id);
        if (_selectedBackup != null) _view.ShowBackupDetail(_selectedBackup);
        else _view.ShowBackups(_backupsList, ShareSheet.Available, FilesPicker.Available);
    }

    private async Task RestoreSelectedBackupAsync(CancellationToken attempt)
    {
        if (_selectedBackup is not { } entry) return;
        string? account = TryAccountId();
        if (account == null)
        {
            _view.SetNotice(Notice.Failure("Cannot restore", "Sign in to Steam first so the app knows which account's saves to restore."));
            _view.ShowBackupDetail(entry);
            return;
        }

        string question = Loc.T("Restore \"{0}\" from {1}?\nYour current saves are automatically backed up first so you can undo this at any time. Your device settings stay unchanged.",
            SaveBackupStore.DescribeKind(entry.Kind), entry.CreatedUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm"));
        if (!await AskBackupConfirmAsync(question, "Restore backup", attempt))
        {
            _view.ShowBackupDetail(entry);
            return;
        }

        _view.ShowWorking("Backing up current saves and restoring...");
        string userRoot = ProjectSettings.GlobalizePath("user://");
        try
        {
            var result = await Task.Run(() => new SaveBackupStore(userRoot).Restore(account, entry.Id, DateTime.UtcNow), attempt);
            GD.Print($"Backup restored: {result.RestoredId} ({result.FilesRestored} files); safety backup {result.SafetyBackupId ?? "none"}.");
            string safety = result.SafetyBackupId != null ? Loc.T(" Your previous saves were saved as a new backup.") : "";
            _view.SetNotice(Notice.Success("Backup restored",
                Loc.T("Restored {0} {1} from {2}.{3}", result.FilesRestored, result.FilesRestored == 1 ? Loc.T("file") : Loc.T("files"), SaveBackupStore.DescribeKind(entry.Kind), safety)));
            await OpenBackupsAsync(preserveNotice: true);
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            GD.PushError("Backup restore failed: " + error);
            _view.SetNotice(Notice.Failure("Restore failed", Loc.T("The backup could not be restored ({0}). Your current saves were left unchanged.", error.GetType().Name)));
            _view.ShowBackupDetail(entry);
        }
    }

    private async Task DeleteSelectedBackupAsync(CancellationToken attempt)
    {
        if (_selectedBackup is not { } entry) return;
        string question = Loc.T("Delete backup \"{0}\" from {1}?\nThis frees disk space and cannot be undone. Your live saves are not affected.",
            SaveBackupStore.DescribeKind(entry.Kind), entry.CreatedUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm"));
        if (!await AskBackupConfirmAsync(question, "Delete backup", attempt))
        {
            _view.ShowBackupDetail(entry);
            return;
        }

        string userRoot = ProjectSettings.GlobalizePath("user://");
        try
        {
            await Task.Run(() => new SaveBackupStore(userRoot).Delete(entry.Id), attempt);
            GD.Print("Backup deleted: ", entry.Id);
            _view.SetNotice(Notice.Success("Backup deleted", Loc.T("Removed backup from {0}.", entry.CreatedUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm"))));
            await OpenBackupsAsync(preserveNotice: true);
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            GD.PushError("Backup delete failed: " + error);
            _view.SetNotice(Notice.Failure("Could not delete backup", Loc.T("The backup could not be deleted ({0}).", error.GetType().Name)));
            _view.ShowBackupDetail(entry);
        }
    }

    private async Task<bool> AskBackupConfirmAsync(string question, string confirmLabel, CancellationToken attempt)
    {
        var answer = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        void Answered(bool first) => answer.TrySetResult(first);
        _view.ChoiceMade += Answered;
        try
        {
            _view.ShowChoice(question, confirmLabel, "Cancel", canGoBack: true, heading: "Save backups");
            return await answer.Task.WaitAsync(attempt);
        }
        finally { _view.ChoiceMade -= Answered; }
    }
}
