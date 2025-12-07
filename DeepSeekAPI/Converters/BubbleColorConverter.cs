using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace DeepSeekAPI.Converters
{
    public class BubbleColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string sender = value as string;
            if (sender == "你")
                return new SolidColorBrush(Color.FromRgb(76, 175, 80)); // 绿色
            else
                return new SolidColorBrush(Color.FromRgb(229, 229, 234)); // 灰色
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
