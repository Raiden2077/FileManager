using System;

namespace FileManager.Models
{
    public class FileSystemItemModel
    {
        private readonly string[] sizeNames = { "байт", "Кбайт", "Мбайт", "Гбайт", "Тбайт" };
        public string Name { get; set; } = string.Empty;
        public DateTime? ModifiedAt { get; set; }
        public bool IsDirectory { get; set; } = false;
        public bool IsDrive { get; set; } = false;
        public bool IsRegularFolder => IsDirectory && !IsDrive;
        public long SizeBytes { get; set; } = 0;
        public string FullPath { get; set; } = string.Empty;
        public string Extension { get; set; } = string.Empty;
        public string FormattedSize
        {
            get
            {
                if(!IsDirectory)
                {
                    int counter = 0;
                    double tmpSize = SizeBytes;

                    while (tmpSize >= 1024 && counter < sizeNames.Length - 1)
                    {
                        tmpSize /= 1024;
                        counter++;
                    }
                    return $"{tmpSize:0.##} {sizeNames[counter]}";
                }
                else { return string.Empty ; }
            }
        }
    }
}
