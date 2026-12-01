using FileManager.Models;
using System;
using System.Collections.Generic;

using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace FileManager.Services
{
    public class LocalFileSystemService : IFileSystem
    {
        public IEnumerable<DriveInfo> GetDrives()
        {
            DriveInfo[] drives = DriveInfo.GetDrives();
            List<DriveInfo> readyDrives = [];
            foreach (DriveInfo drive in drives)
            {
                if (drive.IsReady)
                {
                    readyDrives.Add(drive);
                }
            }
            return readyDrives;
        }
        public async Task<List<FileSystemItemModel>> GetDirectoryContentAsync(string path, CancellationToken ct = default, bool showHiddenFiles = false)
        {
            return await Task.Run(() =>
            {
                var directory = new DirectoryInfo(path);
                FileSystemItemModel rawFile = new();
                List<FileSystemItemModel> formattedDirectoryContent = new();
                var options = new EnumerationOptions()
                {
                    AttributesToSkip = showHiddenFiles ? FileAttributes.None : FileAttributes.Hidden | FileAttributes.System
                };
                try
                {
                    if (directory.Exists)
                    {
                        foreach (var dir in directory.GetDirectories("*", options))
                        {
                            ct.ThrowIfCancellationRequested();
                            if (!showHiddenFiles && dir.Name.StartsWith('.')) continue;
                            rawFile.Name = dir.Name;
                            rawFile.ModifiedAt = dir.LastWriteTimeUtc;
                            rawFile.IsDirectory = true;
                            rawFile.FullPath = dir.FullName;
                            formattedDirectoryContent.Add(rawFile);
                            rawFile = new();
                        }
                        foreach (var file in directory.GetFiles("*", options))
                        {
                            ct.ThrowIfCancellationRequested();
                            if (!showHiddenFiles && file.Name.StartsWith('.')) continue;
                            rawFile.Name = file.Name;
                            rawFile.ModifiedAt = file.LastWriteTimeUtc;
                            rawFile.FullPath = file.FullName;
                            rawFile.Extension = file.Extension;
                            rawFile.SizeBytes = file.Length;
                            formattedDirectoryContent.Add(rawFile);
                            rawFile = new();
                        }
                    }
                    else { return []; }
                }
                catch (Exception ex) when (ex is UnauthorizedAccessException || ex is IOException)
                {
                    return [];
                }
                return formattedDirectoryContent;
            }, ct);
        }
        public async Task CopyAsync(string sourcePath, string destinationDir, IProgress<double>? progress = null, CancellationToken ct = default)
        {
            await Task.Run(async () =>
            {
                try
                {
                    if (File.GetAttributes(sourcePath).HasFlag(FileAttributes.Directory))
                    {
                        sourcePath = Path.TrimEndingDirectorySeparator(sourcePath);
                        var newPath = Path.Combine(destinationDir, Path.GetFileName(sourcePath));
                        await CopyDirectoryAsync(sourcePath, newPath, progress, ct);
                    }
                    else
                    {
                        await CopyFileAsync(sourcePath, destinationDir, progress, ct);
                    }
                }
                catch (Exception ex) when (ex is FileNotFoundException || ex is DirectoryNotFoundException)
                { return; }
            }, ct);
        }
        private async Task CopyFileAsync(string sourcePath, string destinationDir, IProgress<double>? progress = null, CancellationToken ct = default)
        {
            await Task.Run(async () =>
            {
                byte[]? buffer;
                const int bufferSize = 262144;
                using (FileStream ostream = new FileStream(sourcePath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.None,
                    4096,
                    FileOptions.Asynchronous))
                {
                    buffer = new byte[bufferSize];
                    var destinationFilePath = Path.Combine(destinationDir, Path.GetFileName(sourcePath));
                    using (FileStream istream = new FileStream(destinationFilePath,
                        FileMode.Create,
                        FileAccess.Write,
                        FileShare.None,
                        4096,
                        FileOptions.Asynchronous))
                    {
                        int bytesRead;
                        while ((bytesRead = await ostream.ReadAsync(buffer, 0, bufferSize, ct)) > 0)
                        {
                            await istream.WriteAsync(buffer, 0, bytesRead, ct);
                            if (ostream.Length > 0)
                            { progress?.Report((double)istream.Length / ostream.Length * 100); }
                        }
                    }
                }
            }, ct);
        }
        private async Task CopyDirectoryAsync(string sourcePath, string destinationDir, IProgress<double>? progress = null, CancellationToken ct = default)
        {
            await Task.Run(async () =>
            {
                sourcePath += Path.DirectorySeparatorChar;
                destinationDir += Path.DirectorySeparatorChar;

                if (!Path.GetFullPath(destinationDir).StartsWith(Path.GetFullPath(sourcePath)))
                {
                    var directory = Directory.CreateDirectory(destinationDir);
                    if (!directory.Exists) return;
                    sourcePath = Path.TrimEndingDirectorySeparator(sourcePath);
                    destinationDir = Path.TrimEndingDirectorySeparator(destinationDir);
                    foreach (var file in Directory.GetFiles(sourcePath))
                    {
                        await CopyFileAsync(file, destinationDir, progress, ct);
                    }
                    foreach (var dir in Directory.GetDirectories(sourcePath))
                    {
                        await CopyDirectoryAsync(dir, Path.Combine(destinationDir, Path.GetFileName(dir)), progress, ct);
                    }
                }

            }, ct);
        }
        public async Task MoveAsync(string sourcePath, string destinationDir)
        {
            await Task.Run(async () =>
            {
                try
                {
                    await CopyAsync(sourcePath, destinationDir);
                    await DeleteAsync(sourcePath);
                }
                catch (Exception ex) when (ex is FileNotFoundException || ex is DirectoryNotFoundException)
                { return; }
            });
        }
        public async Task DeleteAsync(string targetPath)
        {
            await Task.Run(async () =>
            {
                try
                {
                    if (File.GetAttributes(targetPath).HasFlag(FileAttributes.Directory))
                    {
                        Directory.Delete(targetPath, true);
                    }
                    else
                    {
                        File.Delete(targetPath);
                    }
                }
                catch (Exception ex) when (ex is FileNotFoundException || ex is DirectoryNotFoundException)
                { return; }
            });
        }
        public async Task RenameAsync(string targetPath, string newName)
        {
            await Task.Run(async () =>
            {
                try
                {
                    var parentName = Path.GetDirectoryName(targetPath);
                    if (parentName == null)
                    { return; }
                    else
                    {
                        newName = Path.Combine(parentName, newName);
                        if (File.GetAttributes(targetPath).HasFlag(FileAttributes.Directory))
                        {
                            Directory.Move(targetPath, newName);
                        }
                        else
                        {
                            File.Move(targetPath, newName);
                        }
                    }
                }
                catch (Exception ex) when (ex is FileNotFoundException || ex is DirectoryNotFoundException)
                { return; }
            });
        }
        public async Task CreateDirectoryAsync(string parentPath, string folderName)
        {
            await Task.Run(async () =>
            {
                try
                {
                    var folderPath = Path.Combine(parentPath, folderName);
                    Directory.CreateDirectory(folderPath);
                }
                catch (Exception ex) when (ex is FileNotFoundException || ex is DirectoryNotFoundException)
                { return; }
            });
        }
        public async Task CreateFileAsync(string directoryPath, string fileName)
        {
            await Task.Run(async () =>
            {
                try
                {
                    var filePath = Path.Combine(directoryPath, fileName);
                    using var fs = File.Create(filePath);
                }
                catch (Exception ex) when (ex is FileNotFoundException || ex is DirectoryNotFoundException)
                { return; }
            });
        }
    }
}
