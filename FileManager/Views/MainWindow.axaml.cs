using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using FileManager.Models;
using FileManager.ViewModels;
using System;
using System.ComponentModel;
using System.Linq;

namespace FileManager.Views;

public partial class MainWindow : Window
{
    private MainViewModel? _currentVm;

    public MainWindow()
    {
        InitializeComponent();
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        if (_currentVm is not null)
        {
            _currentVm.PropertyChanged -= OnViewModelPropertyChanged;
        }

        _currentVm = DataContext as MainViewModel;

        if (_currentVm is not null)
        {
            _currentVm.PropertyChanged += OnViewModelPropertyChanged;
        }
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is not MainViewModel vm) return;

        if (e.PropertyName == nameof(MainViewModel.IsDialogOpen) && vm.IsDialogOpen)
        {
            if (!vm.IsDialogInputVisible) return;
            Dispatcher.UIThread.Post(() =>
            {
                DialogInputBox.Focus();
                DialogInputBox.SelectAll();
            }, DispatcherPriority.Input);
        }
        else if (e.PropertyName == nameof(MainViewModel.IsSplitMode))
        {
            var treeCol = WorkspaceGrid.ColumnDefinitions[0];
            if (vm.IsSplitMode)
            {
                treeCol.MinWidth = 0;
                treeCol.Width = new GridLength(0);
            }
            else
            {
                treeCol.MinWidth = 150;
                treeCol.Width = new GridLength(200);
            }
        }
    }

    private void OnLeftPanePressed(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is MainViewModel vm)
            vm.ActivePane = vm.LeftPane;
    }

    private void OnRightPanePressed(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is MainViewModel vm)
            vm.ActivePane = vm.RightPane;
    }

    private async void OnTreeSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (DataContext is MainViewModel vm &&
            e.AddedItems.OfType<DirectoryNodeModel>().FirstOrDefault() is { } node)
        {
            await vm.LeftPane.NavigateToAsync(node.FullPath);
        }
    }
    protected override void OnClosed(EventArgs e)
    {
        (DataContext as IDisposable)?.Dispose();
        base.OnClosed(e);
    }
    private void OnExitClick(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}