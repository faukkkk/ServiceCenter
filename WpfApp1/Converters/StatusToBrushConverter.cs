using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using ServiceCenter.Models;

namespace ServiceCenter.Converters
{
    public class StatusToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is OrderStatus s
                ? s switch
                {
                    OrderStatus.Accepted => new SolidColorBrush(Color.FromRgb(0x6C, 0x75, 0x7D)),
                    OrderStatus.InProgress => new SolidColorBrush(Color.FromRgb(0x2D, 0x6C, 0xDF)),
                    OrderStatus.WaitingPart => new SolidColorBrush(Color.FromRgb(0xE0, 0x8A, 0x1A)),
                    OrderStatus.Ready => new SolidColorBrush(Color.FromRgb(0x28, 0xA7, 0x45)),
                    _ => Brushes.Gray
                }
                : Brushes.Gray;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => Binding.DoNothing;
    }
}