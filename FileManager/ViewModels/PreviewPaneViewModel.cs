using Avalonia.Media.Imaging;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FileManager.Models;
using FileManager.Services;
using LibVLCSharp;
using LibVLCSharp.Avalonia;
using LibVLCSharp.Shared;
using LibVLCSharp.Shared.MediaPlayerElement;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace FileManager.ViewModels
{
    public partial class PreviewPaneViewModel : ViewModelBase, IDisposable
    {
        private bool _isUserScrubbing;
        private MediaPlayer? _subscribedPlayer;
        private readonly IPreview _preview;

        private readonly LibVLC _libVLC;

        private bool disposed = false;

        private CancellationTokenSource? tokenSource;

        [ObservableProperty]
        public partial bool IsPlaying { get; set; } = false;

        [ObservableProperty]
        private double _mediaPosition;

        [ObservableProperty]
        public partial bool IsPreviewVisible { get; set; } = false;

        [ObservableProperty]
        public partial FileSystemItemModel? SelectedItem { get; set; } = null;

        [ObservableProperty]
        public partial string CurrentText { get; set; } = string.Empty;

        [ObservableProperty]
        public partial Bitmap? CurrentImage { get; set; } = null;

        [ObservableProperty]
        public partial string StatusMessage { get; set; } = string.Empty;

        [ObservableProperty]
        public partial Media? CurrentMedia { get; set; } = null;

        [ObservableProperty]
        public partial PreviewModel CurrentKind { get; set; } = PreviewModel.None;

        [ObservableProperty]
        public partial MediaPlayer? CurrentMediaPlayer { get; set; } = null;

        public PreviewPaneViewModel(FileSystemItemModel? selectedItem, IPreview preview, LibVLC libVLC)
        {
            _preview = preview;
            SelectedItem = selectedItem;
            _libVLC = libVLC;
            CurrentMediaPlayer = new MediaPlayer(_libVLC);
            AttachMediaPlayerEvents(CurrentMediaPlayer);
        }

        [RelayCommand]
        public void TogglePlayPause()
        {
            if (CurrentMediaPlayer == null) return;
            if (CurrentMediaPlayer.IsPlaying)
            {
                CurrentMediaPlayer?.Pause();
            }
            else
            {
                CurrentMediaPlayer?.Play();
            }
        }

        [RelayCommand]
        public void SeekBackward()
        {
            if (CurrentMediaPlayer is null) return;
            if (CurrentMediaPlayer.Time >= 0)
            {
                CurrentMediaPlayer?.Time = Math.Max(0, CurrentMediaPlayer.Time - 5000);
            }
        }

        [RelayCommand]
        public void SeekForward()
        {
            if (CurrentMediaPlayer is null) return;
            if (CurrentMediaPlayer.Time >= 0)
            {
                CurrentMediaPlayer?.Time += 5000;
            }
        }

        [RelayCommand]
        public async Task OpenPreview()
        {
            try
            {
                StatusMessage = string.Empty;
                CurrentKind = PreviewModel.None;
                CurrentText = string.Empty;
                CurrentImage?.Dispose();
                CurrentImage = null;
                CurrentMediaPlayer?.Media = null;
                CurrentMedia?.Dispose();
                CurrentMedia = null;
                CurrentMediaPlayer?.Stop();

                if (!IsPreviewVisible) return;
                if (SelectedItem == null) return;
                if (SelectedItem.IsDirectory)
                {
                    CurrentKind = PreviewModel.None;
                    return;
                }

                CurrentKind = _preview.DetectKind(SelectedItem.FullPath);

                switch (CurrentKind)
                {
                    case PreviewModel.Image:
                        await openImagePreviewAsync();
                        break;
                    case PreviewModel.Text:
                        await openTextPreviewAsync();
                        break;
                    case PreviewModel.Audio:
                    case PreviewModel.Video:
                        await openMediaPreviewAsync();
                        CurrentMediaPlayer?.Media = CurrentMedia;
                        break;
                    default:
                        CurrentText = "Формат не поддерживается для предпросмотра.";
                        break;
                }
            }
            catch (OperationCanceledException) { return; }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
                return;
            }
        }

        private async Task openImagePreviewAsync()
        {
            createToken();
            var ct = tokenSource?.Token;
            if (ct is null) return;
            if (SelectedItem == null) return;
            if (disposed) return;
            var currentImage = await _preview.LoadImageAsync(SelectedItem.FullPath, ct.Value);
            if (ct.Value.IsCancellationRequested)
            {
                currentImage.Dispose();
                return;
            }
            CurrentImage = currentImage;
        }

        private async Task openTextPreviewAsync()
        {
            createToken();
            var ct = tokenSource?.Token;
            if (ct is null) return;
            if (SelectedItem == null) return;
            if (disposed) return;
            var currentText = await _preview.LoadTextAsync(SelectedItem.FullPath, ct.Value);
            if (ct.Value.IsCancellationRequested) return;
            else CurrentText = currentText;
        }

        private async Task openMediaPreviewAsync()
        {
            createToken();
            var ct = tokenSource?.Token;
            if (ct is null) return;
            if (SelectedItem == null) return;
            if (disposed) return;
            var currentMedia = await _preview.LoadMediaAsync(_libVLC, SelectedItem.FullPath, ct.Value);
            if (ct.Value.IsCancellationRequested)
            {
                currentMedia.Dispose();
                return;
            }
            else CurrentMedia = currentMedia;
        }
        partial void OnMediaPositionChanged(double value)
        {
            if (!_isUserScrubbing || CurrentMediaPlayer is null)
                return;

            float clamped = (float)Math.Clamp(value, 0.0, 1.0);
            CurrentMediaPlayer.Position = clamped;
        }
        public void BeginScrubbing() => _isUserScrubbing = true;

        public void EndScrubbing()
        {
            _isUserScrubbing = false;
            if (CurrentMediaPlayer != null)
            {
                CurrentMediaPlayer.Position = (float)Math.Clamp(MediaPosition, 0.0, 1.0);
            }
        }

        private void AttachMediaPlayerEvents(MediaPlayer? player)
        {
            DetachMediaPlayerEvents();
            _subscribedPlayer = player;
            if (_subscribedPlayer is not null)
            {
                _subscribedPlayer.PositionChanged += OnPlayerPositionChanged;
                _subscribedPlayer.Playing += OnPlayerPlaying;
                _subscribedPlayer.Paused += OnPlayerPaused;
                _subscribedPlayer.Stopped += OnPlayerStopped;
            }
        }

        private void DetachMediaPlayerEvents()
        {
            if (_subscribedPlayer is not null)
            {
                _subscribedPlayer.PositionChanged -= OnPlayerPositionChanged;
                _subscribedPlayer.Playing -= OnPlayerPlaying;
                _subscribedPlayer.Paused -= OnPlayerPaused;
                _subscribedPlayer.Stopped -= OnPlayerStopped;
                _subscribedPlayer = null;
            }
        }

        private void OnPlayerPlaying(object? sender, EventArgs e) =>
            Dispatcher.UIThread.Post(() => IsPlaying = true);

        private void OnPlayerPaused(object? sender, EventArgs e) =>
            Dispatcher.UIThread.Post(() => IsPlaying = false);

        private void OnPlayerStopped(object? sender, EventArgs e) =>
            Dispatcher.UIThread.Post(() =>
            {
                IsPlaying = false;
                MediaPosition = 0;
            });

        private void OnPlayerPositionChanged(object? sender, MediaPlayerPositionChangedEventArgs e)
        {
            if (_isUserScrubbing)
                return;

            Dispatcher.UIThread.Post(() =>
            {
                if (!_isUserScrubbing)
                {
                    MediaPosition = e.Position;
                }
            });
        }

        private void createToken()
        {
            tokenSource?.Cancel();
            tokenSource?.Dispose();
            tokenSource = new();
        }
        public void Dispose()
        {
            DetachMediaPlayerEvents();
            CurrentMediaPlayer?.Stop();

            CurrentImage?.Dispose();
            CurrentMedia?.Dispose();
            CurrentMediaPlayer?.Dispose();
            tokenSource?.Cancel();
            tokenSource?.Dispose();

            disposed = true;
        }

    }
}
