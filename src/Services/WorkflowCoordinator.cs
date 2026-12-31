using CommunityToolkit.Mvvm.ComponentModel;
using CustomModpackInstaller.Models;
using System.Threading.Tasks;
using System.Threading;
using System;

namespace CustomModpackInstaller.Services;


public sealed class WorkflowCoordinator : ObservableObject, IWorkflowCoordinator
{
    private readonly IManifestService _manifestService;
    // CurrentStep, Manifest, and ErrorLog need to be publicly accessible
    private InstallerStep _currentStep = InstallerStep.ManifestSelection;
    public InstallerStep CurrentStep
    { 
        get => _currentStep;
        private set => SetProperty(ref _currentStep, value);
    }
    
    private ModpackManifest? _manifest;
    public ModpackManifest? Manifest
    {
        get => _manifest;
        private set => SetProperty(ref _manifest, value);
    }

    private string? _errorMessage;
    public string? ErrorMessage
    {
        get => _errorMessage;
        private set => SetProperty(ref _errorMessage, value);
    }

    private float _progress = 0f;
    public float Progress
    {
        get => _progress;
        private set => SetProperty(ref _progress, value);
    }

    private bool _isIndeterminate = false;
    public bool IsIndeterminate
    {
        get => _isIndeterminate;
        private set => SetProperty(ref _isIndeterminate, value);
    }

    public WorkflowCoordinator(IManifestService manifestService)
    {
        _manifestService = manifestService;
    }

    public async Task FetchManifestAsync(
        string url, CancellationToken cancellationToken = default)
    {
        if (CurrentStep != InstallerStep.ManifestSelection)
        {
            throw new InvalidOperationException($"Cannot fetch the manifest on step {CurrentStep}");
        }
        CurrentStep = InstallerStep.FetchingManifest;
        ErrorMessage = null;
        try
        {
            // Progress tracker that reports the progress and if it's indeterminate
            var progress = new Progress<ValueTuple<float, bool>>(progressInfo =>
            {
                Progress = progressInfo.Item1;
                IsIndeterminate = progressInfo.Item2;
            });
            // Get the InstallResult and track with the progress object
            var result = await _manifestService.FetchManifestAsync(url, progress, cancellationToken);

            // If the result is a failure
            if (!result.IsSuccess)
            {
                ErrorMessage = result.ErrorMessage;
                CurrentStep = InstallerStep.ManifestSelection;
            }
            else
            {
                Manifest = result.Value;
                CurrentStep = InstallerStep.ModpackSelection;
            }
        }
        finally
        {
            if (CurrentStep == InstallerStep.FetchingManifest)
            {
                CurrentStep = InstallerStep.ManifestSelection;
            }
        }
    }

    public void GoBack()
    {
        switch (CurrentStep)
        {
            case InstallerStep.ModpackSelection:
                CurrentStep = InstallerStep.ManifestSelection;
                break;
            
            case InstallerStep.Confirmation:
                CurrentStep = InstallerStep.ModpackSelection;
                break;

            case InstallerStep.ManifestSelection:
                break;

            default:
                break;
        }
    }
}