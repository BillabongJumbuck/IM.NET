using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace IMClient.Converters
{
    public class BooleanToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isSentByUser = (bool)value;
            bool isForUser = parameter?.ToString() == "True";
            return isSentByUser == isForUser ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

