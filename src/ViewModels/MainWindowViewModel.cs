using CommunityToolkit.Mvvm.ComponentModel;

namespace CustomModpackInstaller.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial ViewModelBase CurrentPage { get; set; }

    public MainWindowViewModel(ManifestSelectionViewModel ManifestSelectionViewModel)
    {
        CurrentPage = ManifestSelectionViewModel;
    }
}