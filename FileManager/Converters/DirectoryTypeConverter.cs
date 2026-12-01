using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using FileManager.Models;
using System;
using System.Globalization;

namespace FileManager.Converters
{
    public class DirectoryTypeConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is DirectoryNodeType)
            {
                string key = string.Empty;
                switch (value)
                {
                    case DirectoryNodeType.Desktop:
                        key = "DesktopIcon";
                        break;
                    case DirectoryNodeType.Documents:
                        key = "DocumentsIcon";
                        break;
                    case DirectoryNodeType.Videos:
                        key = "VideosIcon";
                        break;
                    case DirectoryNodeType.Pictures:
                        key = "PicturesIcon";
                        break;
                    case DirectoryNodeType.Drive:
                        key = "DriveIcon";
                        break;
                    case DirectoryNodeType.Folder:
                        key = "FolderIcon";
                        break;
                }
                if (Application.Current?.TryFindResource(key, out var resource) is true)
                {
                    return resource;
                }
            }
            return AvaloniaProperty.UnsetValue;
        }
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return AvaloniaProperty.UnsetValue;
        }
    }
}
