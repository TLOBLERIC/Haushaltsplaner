using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace HouseholdApp.Converters;

public class BoolToStatusConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool isCompleted)
        {
            return isCompleted ? "Erledigt" : "Nicht erledigt";
        }
        return "Unbekannt";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}