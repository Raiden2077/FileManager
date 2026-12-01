using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Markup.Xaml;
using FileManager.ViewModels;

namespace FileManager.Views
{
    public partial class FilePaneView : UserControl
    {
        public FilePaneView()
        {
            InitializeComponent();
        }

        private async void OnItemDoubleTapped(object? sender, TappedEventArgs e)
        {
            if (DataContext is FilePanelViewModel vm)
            {
                await vm.OpenSelectedItemCommand.ExecuteAsync(null);
            }
        }
        private async void OnKeyEnterDown(object? sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && sender is TextBox textBox && DataContext is FilePanelViewModel vm)
            {
                await vm.NavigateToAsync(textBox.Text ?? string.Empty);
            }
        }
    }
}