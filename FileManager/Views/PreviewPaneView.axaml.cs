using Avalonia.Controls;
using Avalonia.Input;
using FileManager.ViewModels;

namespace FileManager.Views;

public partial class PreviewPaneView : UserControl
{
    public PreviewPaneView()
    {
        InitializeComponent();
    }

    private void OnSliderPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is PreviewPaneViewModel vm)
            vm.BeginScrubbing();
    }

    private void OnSliderPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (DataContext is PreviewPaneViewModel vm)
            vm.EndScrubbing();
    }

    private void OnSliderPointerCaptureLost(object? sender, PointerCaptureLostEventArgs e)
    {
        if (DataContext is PreviewPaneViewModel vm)
            vm.EndScrubbing();
    }
}