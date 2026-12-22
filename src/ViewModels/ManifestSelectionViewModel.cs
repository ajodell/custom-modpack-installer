using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CustomModpackInstaller.Services;

namespace CustomModpackInstaller.ViewModels;

public partial class ManifestSelectionViewModel : ViewModelBase
{
    // The manifest service
    private readonly IWorkflowCoordinator _workflowCoordinator;

    // The manifest URL
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(FetchManifestCommand))]
    public partial string ManifestUrl { get; set; } = "";

    // Constructor for ManifestSelectionViewModel
    public ManifestSelectionViewModel(IWorkflowCoordinator workflowCoordinator)
    {
        _workflowCoordinator = workflowCoordinator;
    }

    // Method for checking if there's text in the box
    private bool CanGetUrl() => !string.IsNullOrWhiteSpace(ManifestUrl);

    // Command for getting the file from the URL, goes through coordinator
    [RelayCommand (CanExecute = nameof(CanGetUrl))]
    private async Task FetchManifest()
    {
        await _workflowCoordinator.FetchManifestAsync(ManifestUrl);
    }
}