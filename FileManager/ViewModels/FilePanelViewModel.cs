using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FileManager.Models;
using FileManager.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace FileManager.ViewModels
{
    public partial class FilePanelViewModel : ViewModelBase
    {
        private readonly IFileSystem _fileSystem;
        private Stack<string> back;
        private Stack<string> forward;
        private CancellationTokenSource? tokenSource;
        public FilePanelViewModel() : this(new LocalFileSystemService()) { }
        public FilePanelViewModel(IFileSystem fileSystem)
        {
            _fileSystem = fileSystem;
            Drives = _fileSystem.GetDrives();
            back = new();
            forward = new();
            tokenSource = new();
            LoadDrives();
        }

        [ObservableProperty]
        public partial DriveInfo? SelectedDrive { get; set; } = null;

        [ObservableProperty]
        public partial string CurrentPath { get; set; } = string.Empty;

        [ObservableProperty]
        public partial FileSystemItemModel? SelectedItem { get; set; } = null;

        [ObservableProperty]
        public partial string StatusMessage { get; set; } = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsSearchEmpty))]
        public partial string SearchQuery { get; set; } = string.Empty;

        [ObservableProperty]
        public partial bool ShowHiddenFiles { get; set; } = false;
        public bool IsSearchEmpty => string.IsNullOrEmpty(SearchQuery);
        private List<FileSystemItemModel> _cashedDirectoryContent = [];
        public IEnumerable<DriveInfo> Drives { get; set; } = [];
        public ObservableCollection<FileSystemItemModel> DirectoryContent { get; set; } = [];
        public event Action<string>? ErrorOccurred;

        [RelayCommand]
        public async Task NavigateToAsync(string path)
        {
            await NavigateInternalAsync(path, true);
        }
        private async Task NavigateInternalAsync(string path, bool addToHistory = true)
        {
            tokenSource?.Cancel();
            tokenSource?.Dispose();
            tokenSource = new();
            try
            {
                ErrorOccurred?.Invoke(string.Empty);
                if (path != CurrentPath)
                {
                    if (!string.IsNullOrEmpty(path))
                    {
                        var newDirectoryContent = await _fileSystem.GetDirectoryContentAsync(path, tokenSource.Token, ShowHiddenFiles);
                        _cashedDirectoryContent.Clear();
                        if (addToHistory)
                        {
                            back.Push(CurrentPath);
                            forward.Clear();
                        }
                        foreach (var item in newDirectoryContent)
                        {
                            _cashedDirectoryContent?.Add(item);
                        }
                        SearchQuery = string.Empty;
                        ApplyFilter();
                        CurrentPath = path;
                    }
                    else
                    {
                        SearchQuery = string.Empty;
                        LoadDrives();
                        CurrentPath = path;
                    }
                }
            }
            catch (UnauthorizedAccessException) { ErrorOccurred?.Invoke("Отсутствуют права доступа к этой папке"); }
            catch (DirectoryNotFoundException) { ErrorOccurred?.Invoke("Папка не найдена"); }
            catch (IOException ex) { ErrorOccurred?.Invoke(ex.Message); }
            catch (Exception ex) when (ex is OperationCanceledException) { return; }
        }

        [RelayCommand]
        public async Task GoBackAsync()
        {
            if (back.Count > 0)
            {
                forward.Push(CurrentPath);
                await NavigateInternalAsync(back.Pop(), false);
            }
        }

        [RelayCommand]
        public async Task GoForwardAsync()
        {
            if (forward.Count > 0)
            {
                back.Push(CurrentPath);
                await NavigateInternalAsync(forward.Pop(), false);
            }
        }

        [RelayCommand]
        public async Task GoUpAsync()
        {
            if (!string.IsNullOrWhiteSpace(CurrentPath))
            {
                var parentPath = Directory.GetParent(CurrentPath);
                if (parentPath != null)
                {
                    await NavigateInternalAsync(parentPath.FullName);
                }
                else
                {
                    await NavigateInternalAsync(string.Empty);
                }
            }
        }

        [RelayCommand]
        public async Task OpenSelectedItemAsync()
        {
            if (SelectedItem != null)
            {
                if (SelectedItem.IsDirectory == true)
                {
                    await NavigateInternalAsync(SelectedItem.FullPath);
                }
                else
                {
                    ProcessStartInfo process = new();
                    process.UseShellExecute = true;
                    process.FileName = SelectedItem.FullPath;
                    try { Process.Start(process); }
                    catch (Exception ex) when (ex is Win32Exception) { ErrorOccurred?.Invoke(ex.Message); }
                }
            }
        }

        [RelayCommand]
        public void ClearSearch() => SearchQuery = string.Empty;

        [RelayCommand]
        public async Task RefreshAsync()
        {
            if (string.IsNullOrEmpty(CurrentPath))
            {
                LoadDrives();
                return;
            }
            try
            {
                var newDirectoryContent = await _fileSystem.GetDirectoryContentAsync(CurrentPath, default, ShowHiddenFiles);
                _cashedDirectoryContent.Clear();
                foreach (var item in newDirectoryContent)
                {
                    _cashedDirectoryContent.Add(item);
                }
                ApplyFilter();
            }
            catch (UnauthorizedAccessException) { ErrorOccurred?.Invoke("Отсутствуют права доступа к этой папке"); }
            catch (DirectoryNotFoundException) { ErrorOccurred?.Invoke("Папка не найдена"); }
            catch (IOException ex) { ErrorOccurred?.Invoke(ex.Message); }
            catch (Exception ex) when (ex is OperationCanceledException) { return; }
        }
        async partial void OnSelectedDriveChanged(DriveInfo? value)
        {
            if (value != null)
            {
                await NavigateInternalAsync(value.RootDirectory.FullName);
            }
        }
        private void ApplyFilter()
        {
            DirectoryContent?.Clear();
            if (string.IsNullOrWhiteSpace(SearchQuery))
            {
                foreach (var item in _cashedDirectoryContent)
                {
                    DirectoryContent?.Add(item);
                }
            }
            else
            {
                var filtered = _cashedDirectoryContent.Where(e => e.Name.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase));
                foreach (var item in filtered)
                {
                    DirectoryContent?.Add(item);
                }
            }
        }
        partial void OnSearchQueryChanged(string value) => ApplyFilter();
        private void LoadDrives()
        {
            _cashedDirectoryContent.Clear();
            foreach (var item in _fileSystem.GetDrives())
            {
                FileSystemItemModel drive = new();
                drive.Name = item.Name;
                drive.FullPath = item.RootDirectory.FullName;
                drive.IsDrive = true;
                drive.IsDirectory = true;
                drive.Extension = "Локальный диск";
                _cashedDirectoryContent.Add(drive);
            }
            ApplyFilter();
        }
        async partial void OnShowHiddenFilesChanged(bool value)
        {
            await RefreshAsync();
        }
    }
}
