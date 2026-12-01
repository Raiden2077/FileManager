using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using FileManager.Models;
using System;
using System.Globalization;

namespace FileManager.Converters
{
    public class DirectoryColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is DirectoryNodeType)
            {
                string key = string.Empty;
                switch (value)
                {
                    case DirectoryNodeType.Desktop:
                        key = "DesktopBrush";
                        break;
                    case DirectoryNodeType.Documents:
                        key = "DocumentsBrush";
                        break;
                    case DirectoryNodeType.Videos:
                        key = "VideosBrush";
                        break;
                    case DirectoryNodeType.Pictures:
                        key = "PicturesBrush";
                        break;
                    case DirectoryNodeType.Drive:
                        key = "DriveBrush";
                        break;
                    case DirectoryNodeType.Folder:
                        key = "FolderBrush";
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
