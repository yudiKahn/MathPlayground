using System;
using System.Globalization;
using System.Windows.Data;

namespace Base.WPF.Converters;

public class OffsetConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is double originalValue && double.TryParse(parameter.ToString(), out double offset))
        {
            return originalValue + offset;
        }
        return value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
public class MultipleConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is double originalValue && double.TryParse(parameter.ToString(), out double offset))
        {
            if (offset!=0)
                return originalValue * offset;
            
        }
        return value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}