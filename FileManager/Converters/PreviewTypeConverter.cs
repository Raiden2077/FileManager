using Avalonia.Data.Converters;
using FileManager.Models;
using System;
using System.Globalization;

namespace FileManager.Converters
{
    public class PreviewTypeConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is PreviewModel kind && parameter is string target)
            {
                return target switch
                {
                    "Image" => kind == PreviewModel.Image,
                    "Media" => kind == PreviewModel.Audio || kind == PreviewModel.Video,
                    "Text" => kind == PreviewModel.Text || kind == PreviewModel.Unsupported || kind == PreviewModel.None,
                    _ => false
                };
            }
            return false;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}