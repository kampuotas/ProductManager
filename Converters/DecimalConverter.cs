using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace ProductManager.Converters
{
    public class DecimalConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is decimal d)
                return d.ToString(culture);
            return "0";
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var s = value as string;
            if (string.IsNullOrWhiteSpace(s))
                return 0m;

            if (decimal.TryParse(s, NumberStyles.Number, culture, out var d))
                return d < 0m ? 0m : d;

            return 0m;
        }
    }
}
