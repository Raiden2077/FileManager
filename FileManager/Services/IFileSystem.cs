using FileManager.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace FileManager.Services
{
    public interface IFileSystem
    {
        public IEnumerable<DriveInfo> GetDrives();
        public Task<List<FileSystemItemModel>> GetDirectoryContentAsync(string path, CancellationToken ct = default, bool showHiddenFiles = false);
        public Task CopyAsync(string sourcePath, string destinationDir, IProgress<double>? progress = null, CancellationToken ct = default);
        public Task MoveAsync(string sourcePath, string destinationDir);
        public Task DeleteAsync(string targetPath);
        public Task RenameAsync(string targetPath, string newName);
        public Task CreateDirectoryAsync(string parentPath, string folderName);
        public Task CreateFileAsync(string parentPath, string fileName);
    }
}
