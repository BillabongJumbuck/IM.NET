using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace IMClient.Converters
{
    public class MessageForegroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isSentByUser = (bool)value;
            return isSentByUser ? new SolidColorBrush(Colors.Black)
                               : new SolidColorBrush(Colors.Black);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
} 