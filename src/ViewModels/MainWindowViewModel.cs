using CommunityToolkit.Mvvm.ComponentModel;
using CustomModpackInstaller.Services;
using System.ComponentModel;

namespace CustomModpackInstaller.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{  
    // The workflow coordinator
    private IWorkflowCoordinator _workflowCoordinator;

    // All the ViewModels
    private ManifestSelectionViewModel _manifestSelectionViewModel;
    private ProgressViewModel _progressViewModel;
    // private ModpackSelectionViewModel _modpackSelectionViewModel;

    [ObservableProperty]
    public partial ViewModelBase CurrentPage { get; set; }

    public MainWindowViewModel(IWorkflowCoordinator workflowCoordinator, 
                               ManifestSelectionViewModel manifestSelectionViewModel, 
                               ProgressViewModel progressViewModel)
    {
        _workflowCoordinator = workflowCoordinator;
        _manifestSelectionViewModel = manifestSelectionViewModel;
        _progressViewModel = progressViewModel;

        // Subscribe OnWorkflowPropertyChanged to _workflowCoordinator notifications
        _workflowCoordinator.PropertyChanged += OnWorkflowPropertyChanged;
        CurrentPage = _manifestSelectionViewModel;
    }

    // Method that runs when a property in _workflowCoordinator changes
    private void OnWorkflowPropertyChanged(object? sender, PropertyChangedEventArgs args)
    {   
        // Updates the current page if CurrentStep is what changed
        if (args.PropertyName == nameof(IWorkflowCoordinator.CurrentStep))
        {
            System.Console.WriteLine($"WorkflowCoordinator.CurrentStep updated. CurrentPage is {CurrentPage}");
            UpdateCurrentPage();
            System.Console.WriteLine($"Page updated. CurrentPage is {CurrentPage}");
        }
    }

    private void UpdateCurrentPage()
    {
        // Use switch statement based on the CurrentStep in _workflowCoordinator
        switch (_workflowCoordinator.CurrentStep)
        {
            case InstallerStep.ManifestSelection:
                CurrentPage = _manifestSelectionViewModel;
                break;
            case InstallerStep.FetchingManifest:
                CurrentPage = _progressViewModel;
                break;
            default:
                CurrentPage = _manifestSelectionViewModel;
                break;
        }
    }
}