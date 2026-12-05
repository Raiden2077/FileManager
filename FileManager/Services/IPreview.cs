using Avalonia.Media.Imaging;
using FileManager.Models;
using LibVLCSharp.Shared;
using System.Threading;
using System.Threading.Tasks;

namespace FileManager.Services
{
    public interface IPreview
    {
        public PreviewModel DetectKind(string filePath);
        public Task<string> LoadTextAsync(string filePath, CancellationToken ct = default);
        public Task<Bitmap> LoadImageAsync(string filePath, CancellationToken ct = default);
        public Task<Media> LoadMediaAsync(LibVLC libVLC, string filePath, CancellationToken ct = default);

    }
}
