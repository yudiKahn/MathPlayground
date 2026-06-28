using System;
using System.Globalization;
using System.Windows.Data;

namespace Base.WPF.Converters;

public class EqualsConverter : IValueConverter
{
    public object TrueValue { get; set; } = true;
    public object FalseValue { get; set; } = false;
    
    
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value == parameter)
            return TrueValue;

        if (value?.ToString() == parameter?.ToString())
            return TrueValue;

        return FalseValue;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return Binding.DoNothing;
    }
}