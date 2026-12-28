using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using CustomModpackInstaller.Models;

namespace CustomModpackInstaller.Services;

public enum InstallerStep
{
    ManifestSelection,
    FetchingManifest,
    ModpackSelection,
    Installing,
    Confirmation
}

public interface IWorkflowCoordinator : INotifyPropertyChanged
{
    InstallerStep CurrentStep { get; }
    ModpackManifest? Manifest { get; }
    string? ErrorMessage { get; }

    ValueTuple<int, bool> ProgressInfo { get; }

    Task FetchManifestAsync(string url, CancellationToken cancellationToken = default);
    void GoBack();
}