using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using FileManager.Models;
using FileManager.ViewModels;
using System;
using System.ComponentModel;
using System.Linq;

namespace FileManager.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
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
    private void OnExitClick(object? sender, RoutedEventArgs e)
    {
        Close();
    }
    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        if (DataContext is MainViewModel vm)
        {
            vm.PropertyChanged += OnViewModelPropertyChanged;
        }
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.IsSplitMode) && sender is MainViewModel vm)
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
}