using System;
using System.Diagnostics.CodeAnalysis;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using CustomModpackInstaller.ViewModels;
using CustomModpackInstaller.Views;

namespace CustomModpackInstaller;

/// <summary>
/// Given a view model, returns the corresponding view if possible.
/// </summary>
public class ViewLocator : IDataTemplate
{
    public Control? Build(object? param)
    {
        // Where to register any new bindings of ViewModels to Views
        return param switch
        {
            ManifestSelectionViewModel => new ManifestSelectionView(),
            ProgressViewModel => new ProgressView(),
            _ => new TextBlock { Text = $"No View for {param!.GetType().Name}"}
        };
    }

    public bool Match(object? data)
    {
        return data is ViewModelBase;
    }
}
