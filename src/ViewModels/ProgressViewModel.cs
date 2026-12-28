using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading;

namespace CustomModpackInstaller.ViewModels;

public partial class ProgressViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Title { get; set; } = "Working...";

    [ObservableProperty]
    public partial double Progress { get; set; }

    [ObservableProperty]
    public partial bool IsComplete { get; set; }

    [ObservableProperty]
    public partial bool IsCancellable { get; set; } = true;

    [ObservableProperty]
    public partial bool IsIndeterminate { get; set; }

    public ObservableCollection<string> LogLines { get; } = new();

    private readonly CancellationTokenSource _cts = new();

    public ProgressViewModel()
    {
        
    }

    public CancellationToken CancellationToken => _cts.Token;

    [RelayCommand(CanExecute = nameof(IsCancellable))]
    private void Cancel() => _cts.Cancel();

    public void AppendLog(string message)
    {
        LogLines.Add(message);
    }
}