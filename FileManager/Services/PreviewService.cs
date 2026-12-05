using Avalonia.Media.Imaging;
using LibVLCSharp;
using LibVLCSharp.Avalonia;
using LibVLCSharp.Shared;
using FileManager.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace FileManager.Services
{
    public sealed class PreviewService : IPreview
    {
        private const long MaxTextBytes = 5 * 1024 * 1024;

        private static readonly HashSet<string> TextExtensions =
            new(StringComparer.OrdinalIgnoreCase) { ".txt", ".log", ".md", ".json", ".xml", ".csv" };

        private static readonly HashSet<string> ImageExtensions =
            new(StringComparer.OrdinalIgnoreCase) { ".png", ".jpg", ".jpeg", ".bmp", ".webp" };

        private static readonly HashSet<string> AudioExtensions =
            new(StringComparer.OrdinalIgnoreCase) { ".mp3", ".wav", ".ogg", ".m4a" };

        private static readonly HashSet<string> VideoExtensions =
            new(StringComparer.OrdinalIgnoreCase) { ".mp4", ".mkv", ".avi", ".mov", ".webm" };
        public PreviewModel DetectKind(string filePath)
        {
            var ext = Path.GetExtension(filePath);
            if (TextExtensions.Contains(ext)) return PreviewModel.Text;
            if (ImageExtensions.Contains(ext)) return PreviewModel.Image;
            if (AudioExtensions.Contains(ext)) return PreviewModel.Audio;
            if (VideoExtensions.Contains(ext)) return PreviewModel.Video;
            return PreviewModel.Unsupported;
        }
        public async Task<string> LoadTextAsync(string filePath, CancellationToken ct = default)
        {
            var info = new FileInfo(filePath);
            if (!info.Exists) throw new FileNotFoundException("Файл не найден.", filePath);

            if (info.Length > MaxTextBytes)
            {
                return $"Файл слишком большой для предпросмотра ({info.Length / (1024.0 * 1024.0):F1} МБ). Лимит: {MaxTextBytes / (1024 * 1024)} МБ.";
            }

            return await File.ReadAllTextAsync(filePath, ct);
        }
        public async Task<Bitmap> LoadImageAsync(string filePath, CancellationToken ct = default)
        {
            var bytes = await File.ReadAllBytesAsync(filePath, ct);
            using var ms = new MemoryStream(bytes);
            return new Bitmap(ms);
        }

        public async Task<Media> LoadMediaAsync(LibVLC libVLC, string filePath, CancellationToken ct = default)
        {
            return await Task.Run(() => new Media(libVLC, filePath, FromType.FromPath), ct);
        }

    }
}
