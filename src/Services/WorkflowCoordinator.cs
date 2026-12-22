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
            // Get the InstallResult
            var result = await _manifestService.FetchManifestAsync(url, cancellationToken);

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