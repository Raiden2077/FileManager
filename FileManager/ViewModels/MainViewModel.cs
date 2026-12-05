using Avalonia;
using Avalonia.Controls;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FileManager.Models;
using FileManager.Services;
using LibVLCSharp.Shared;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace FileManager.ViewModels;

public partial class MainViewModel : ViewModelBase, IDisposable
{
    private readonly IFileSystem _fileSystem;
    private readonly IPreview _preview;
    private readonly LibVLC _libVLC;
    private string _pendingDeletePath = string.Empty;
    private bool _disposed = false;
    public FilePanelViewModel LeftPane { get; set; }
    public FilePanelViewModel RightPane { get; set; }
    public PreviewPaneViewModel PreviewPane { get; set; }
    private List<(string DisplayName, Environment.SpecialFolder Folder, DirectoryNodeType NodeType)> quickAcces = [("Рабочий стол", Environment.SpecialFolder.Desktop, DirectoryNodeType.Desktop),
            ("Документы", Environment.SpecialFolder.MyDocuments, DirectoryNodeType.Documents),
            ("Изображения", Environment.SpecialFolder.MyPictures, DirectoryNodeType.Pictures),
            ("Видео", Environment.SpecialFolder.MyVideos, DirectoryNodeType.Videos)];
    public MainViewModel() : this(new LocalFileSystemService(), new PreviewService(), new FilePanelViewModel(), new FilePanelViewModel()) { }
    public MainViewModel(IFileSystem fileSystem, IPreview preview, FilePanelViewModel leftPane, FilePanelViewModel rightPane)
    {
        _fileSystem = fileSystem;
        _preview = preview;
        LeftPane = leftPane;
        RightPane = rightPane;
        _libVLC = new LibVLC();
        PreviewPane = new PreviewPaneViewModel(ActivePane?.SelectedItem, _preview, _libVLC);
        LeftPane.ErrorOccurred += msg => StatusMessage = msg;
        RightPane.ErrorOccurred += msg => StatusMessage = msg;
        ActivePane = LeftPane;
        BuildDirectoryTree();
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsLeftPaneActive), nameof(IsRightPaneActive))]
    public partial FilePanelViewModel ActivePane { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsLeftPaneActive), nameof(IsRightPaneActive))]
    public partial bool IsSplitMode { get; set; } = false;

    [ObservableProperty]
    public partial ClipboardItem? Clipboard { get; set; } = null;

    [ObservableProperty]
    public partial double OperationProgress { get; set; } = 0;

    [ObservableProperty]
    public partial bool IsBusy { get; set; } = false;

    [ObservableProperty]
    public partial string StatusMessage { get; set; } = string.Empty;

    [ObservableProperty]
    public partial ObservableCollection<DirectoryNodeModel> DirectoryTree { get; set; } = [];

    [ObservableProperty]
    public partial bool IsDialogOpen { get; set; } = false;

    [ObservableProperty]
    public partial string DialogTitle { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string InputName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool IsDialogInputVisible { get; set; } = true;

    [ObservableProperty]
    public partial bool IsAboutOpen { get; set; } = false;

    [ObservableProperty]
    public partial string AppVersion { get; set; } = "1.0.0";

    [ObservableProperty]
    public partial string AuthorName { get; set; } = "Бурдин Данил, Н253Б";

    [ObservableProperty]
    public partial string AppName { get; set; } = "Tandem";

    [ObservableProperty]
    public partial bool ShowHiddenFiles { get; set; } = false;

    [ObservableProperty]
    public partial string ShowHiddenFilesButtonText { get; set; } = "Показывать скрытые файлы";
    public bool IsLeftPaneActive => IsSplitMode && ActivePane == LeftPane;
    public bool IsRightPaneActive => IsSplitMode && ActivePane == RightPane;

    private DialogMode _dialogMode = DialogMode.None;

    [RelayCommand]
    public void ToggleSplitMode()
    {
        if (IsSplitMode)
        {
            IsSplitMode = false;
            ActivePane = LeftPane;
        }
        else
        {
            PreviewPane.IsPreviewVisible = false;
            IsSplitMode = true;
        }
    }

    [RelayCommand]
    public async Task OpenInSecondPane(string? folderPath)
    {
        if (!IsSplitMode) IsSplitMode = true;
        ActivePane = RightPane;
        if (folderPath != null)
        {
            await RightPane.NavigateToAsync(folderPath);
        }
        else
        {
            var defaultDrive = RightPane.Drives.FirstOrDefault();
            if (defaultDrive != null) await RightPane.NavigateToAsync(defaultDrive.RootDirectory.FullName);
        }

    }

    [RelayCommand]
    public async Task CopyAsync()
    {
        if (!isValid()) return;
        if (IsSplitMode)
        {
            var targetPane = ActivePane == LeftPane ? RightPane : LeftPane;
            if (ActivePane.CurrentPath == targetPane.CurrentPath)
            {
                StatusMessage = "Недопустимая операция!";
                return;
            }
            IsBusy = true;
            try
            {
                var progress = new Progress<double>(p => OperationProgress = p);
                await _fileSystem.CopyAsync(ActivePane.SelectedItem!.FullPath, targetPane.CurrentPath, progress);
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
            }
            finally
            {
                IsBusy = false;
                OperationProgress = 0;
                await LeftPane.RefreshAsync();
                await RightPane.RefreshAsync();
            }
        }
        else
        {
            Clipboard = new(ActivePane.SelectedItem!.FullPath, false);
            StatusMessage = "Скопировано!";
        }
    }

    [RelayCommand]
    public async Task MoveAsync()
    {
        if (!isValid()) return;
        if (IsSplitMode)
        {
            var targetPane = ActivePane == LeftPane ? RightPane : LeftPane;
            if (ActivePane.CurrentPath == targetPane.CurrentPath)
            {
                StatusMessage = "Недопустимая операция!";
                return;
            }
            IsBusy = true;
            try
            {
                await _fileSystem.MoveAsync(ActivePane.SelectedItem!.FullPath, targetPane.CurrentPath);
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
            }
            finally
            {
                IsBusy = false;
                OperationProgress = 0;
                await LeftPane.RefreshAsync();
                await RightPane.RefreshAsync();
            }
        }
        else
        {
            Clipboard = new(ActivePane.SelectedItem!.FullPath, true);
            StatusMessage = "Вырезано!";
        }
    }

    [RelayCommand]
    public async Task PasteAsync()
    {
        if (Clipboard is null) return;
        if (string.IsNullOrEmpty(ActivePane.CurrentPath)) return;
        if (Path.GetDirectoryName(Clipboard.SourcePath) == ActivePane.CurrentPath) return;
        try
        {
            IsBusy = true;
            if (Clipboard.IsCut)
            {
                await _fileSystem.MoveAsync(Clipboard.SourcePath, ActivePane.CurrentPath);
                Clipboard = null;
            }
            else
            {
                var progress = new Progress<double>(p => OperationProgress = p);
                await _fileSystem.CopyAsync(Clipboard.SourcePath, ActivePane.CurrentPath, progress);
            }
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
            OperationProgress = 0;
            await ActivePane.RefreshAsync();
        }
    }

    [RelayCommand]
    public void DeletionRequest()
    {
        if (IsBusy || IsDialogOpen || ActivePane.SelectedItem is null) return;
        var item = ActivePane.SelectedItem;
        if (item.IsDrive)
        {
            StatusMessage = "Нельзя удалить диск.";
            return;
        }
        _pendingDeletePath = item.FullPath;
        DialogTitle = item.IsDirectory
            ? $"Удалить папку «{item.Name}» со всем содержимым?"
            : $"Удалить файл «{item.Name}»?";
        InputName = string.Empty;
        IsDialogInputVisible = false;
        _dialogMode = DialogMode.ConfirmDelete;
        IsDialogOpen = true;
    }

    public async Task DeleteAsync(string path)
    {
        try
        {
            await _fileSystem.DeleteAsync(path);
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
        if (IsSplitMode)
        {
            await LeftPane.RefreshAsync();
            await RightPane.RefreshAsync();
        }
        else { await ActivePane.RefreshAsync(); }
    }

    [RelayCommand]
    public async Task RenameAsync(string newName)
    {
        if (!isValid()) return;
        try
        {
            await _fileSystem.RenameAsync(ActivePane.SelectedItem!.FullPath, newName);
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
        if (IsSplitMode)
        {
            await LeftPane.RefreshAsync();
            await RightPane.RefreshAsync();
        }
        else { await ActivePane.RefreshAsync(); }
    }

    [RelayCommand]
    public async Task CreateDirectoryAsync(string folderName)
    {
        if (IsBusy || string.IsNullOrWhiteSpace(folderName) || string.IsNullOrEmpty(ActivePane.CurrentPath)) return;
        try
        {
            await _fileSystem.CreateDirectoryAsync(ActivePane.CurrentPath, folderName);
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
        if (IsSplitMode)
        {

            await LeftPane.RefreshAsync();
            await RightPane.RefreshAsync();
        }
        else { await ActivePane.RefreshAsync(); }
    }

    [RelayCommand]
    public async Task CreateFileAsync(string fileName)
    {
        if (IsBusy || string.IsNullOrWhiteSpace(fileName) || string.IsNullOrEmpty(ActivePane.CurrentPath)) return;
        try
        {
            await _fileSystem.CreateFileAsync(ActivePane.CurrentPath, fileName);
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
        if (IsSplitMode)
        {

            await LeftPane.RefreshAsync();
            await RightPane.RefreshAsync();
        }
        else { await ActivePane.RefreshAsync(); }
    }

    [RelayCommand]
    public async Task LoadSubDirectoriesAsync(DirectoryNodeModel node)
    {
        node.SubDirectories.Clear();
        try
        {
            foreach (var item in await _fileSystem.GetDirectoryContentAsync(node.FullPath, default, ShowHiddenFiles))
            {
                if (item.IsDirectory)
                {
                    DirectoryNodeModel subNode = new();
                    DirectoryNodeModel plug = new();
                    subNode.FullPath = item.FullPath;
                    subNode.Name = item.Name;
                    subNode.SubDirectories.Add(plug);
                    subNode.DelegateLoadSubDirectories = LoadSubDirectoriesAsync;
                    node.SubDirectories.Add(subNode);
                }
            }
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
            node.IsExpanded = false;
        }
    }

    [RelayCommand]
    public void OpenCreateDirectoryDialog()
    {
        if (string.IsNullOrEmpty(ActivePane.CurrentPath) || IsDialogOpen) return;
        DialogTitle = "Введите название папки...";
        InputName = string.Empty;
        IsDialogInputVisible = true;
        _dialogMode = DialogMode.CreateDirectory;
        IsDialogOpen = true;
    }

    [RelayCommand]
    public void OpenCreateFileDialog()
    {
        if (string.IsNullOrEmpty(ActivePane.CurrentPath) || IsDialogOpen) return;
        DialogTitle = "Введите название файла...";
        InputName = string.Empty;
        IsDialogInputVisible = true;
        _dialogMode = DialogMode.CreateFile;
        IsDialogOpen = true;
    }

    [RelayCommand]
    public void OpenRenameDialog()
    {
        if (string.IsNullOrEmpty(ActivePane.CurrentPath) || ActivePane.SelectedItem is null || IsDialogOpen) return;
        DialogTitle = "Введите новое название...";
        InputName = ActivePane.SelectedItem.Name;
        IsDialogInputVisible = true;
        _dialogMode = DialogMode.Rename;
        IsDialogOpen = true;
    }

    [RelayCommand]
    public void CancelDialog()
    {
        IsDialogOpen = false;
        InputName = string.Empty;
        _pendingDeletePath = string.Empty;
        _dialogMode = DialogMode.None;
    }

    [RelayCommand]
    public async Task ConfirmDialogAsync()
    {
        if (_dialogMode == DialogMode.ConfirmDelete)
        {
            var pathToDelete = _pendingDeletePath;
            IsDialogOpen = false;
            InputName = string.Empty;
            _pendingDeletePath = string.Empty;
            _dialogMode = DialogMode.None;

            if (!string.IsNullOrEmpty(pathToDelete))
            {
                await DeleteAsync(pathToDelete);
            }
            return;
        }

        if (string.IsNullOrWhiteSpace(InputName)) return;
        switch (_dialogMode)
        {
            case DialogMode.CreateDirectory:
                await CreateDirectoryAsync(InputName);
                break;
            case DialogMode.CreateFile:
                await CreateFileAsync(InputName);
                break;
            case DialogMode.Rename:
                await RenameAsync(InputName);
                break;
        }
        IsDialogOpen = false;
        InputName = string.Empty;
        _pendingDeletePath = string.Empty;
        _dialogMode = DialogMode.None;
    }

    [RelayCommand]
    public void ToggleTheme()
    {
        if (Application.Current?.ActualThemeVariant == ThemeVariant.Dark)
        {
            Application.Current.RequestedThemeVariant = ThemeVariant.Light;
        }
        else
        {
            Application.Current?.RequestedThemeVariant = ThemeVariant.Dark;
        }
    }

    [RelayCommand]
    public void OpenAbout() => IsAboutOpen = true;

    [RelayCommand]
    public void CloseAbout() => IsAboutOpen = false;

    [RelayCommand]
    public void ClosePreview()
    {
        PreviewPane.SelectedItem = null;
        PreviewPane.IsPreviewVisible = false;
        PreviewPane.CurrentMediaPlayer?.Stop();
        PreviewPane.MediaPosition = 0;
    }

    [RelayCommand]
    public async Task OpenPreviewAsync()
    {
        if (ActivePane.SelectedItem != null)
        {
            PreviewPane.SelectedItem = ActivePane.SelectedItem;
            PreviewPane.IsPreviewVisible = true;
            await PreviewPane.OpenPreviewCommand.ExecuteAsync(null);
        }
    }
    [RelayCommand]
    public void ToggleShowingHiddenFiles()
    {
        ShowHiddenFiles = !ShowHiddenFiles;
        ShowHiddenFilesButtonText = !ShowHiddenFiles ? "Показывать скрытые файлы" : "Скрывать скрытые файлы";
    }
    private bool isValid()
    {
        if (IsBusy || ActivePane.SelectedItem == null) return false;
        else return true;
    }
    private void BuildDirectoryTree()
    {
        DirectoryTree.Clear();
        foreach (var folder in quickAcces)
        {
            var path = Environment.GetFolderPath(folder.Item2);
            if (Directory.Exists(path))
            {
                DirectoryNodeModel directoryNode = new();
                DirectoryNodeModel plug = new();
                directoryNode.Name = folder.Item1;
                directoryNode.FullPath = path;
                directoryNode.NodeType = folder.Item3;
                directoryNode.DelegateLoadSubDirectories = LoadSubDirectoriesAsync;
                directoryNode.SubDirectories.Add(plug);
                DirectoryTree.Add(directoryNode);
            }
        }

        foreach (var drive in _fileSystem.GetDrives())
        {
            DirectoryNodeModel directoryNode = new();
            DirectoryNodeModel plug = new();
            directoryNode.Name = drive.Name;
            directoryNode.FullPath = drive.RootDirectory.FullName;
            directoryNode.NodeType = DirectoryNodeType.Drive;
            directoryNode.DelegateLoadSubDirectories = LoadSubDirectoriesAsync;
            directoryNode.SubDirectories.Add(plug);
            DirectoryTree.Add(directoryNode);
        }
    }
    partial void OnShowHiddenFilesChanged(bool value)
    {
        LeftPane.ShowHiddenFiles = value;
        RightPane.ShowHiddenFiles = value;
        BuildDirectoryTree();
    }
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        PreviewPane.Dispose();
        _libVLC.Dispose();
    }

}
