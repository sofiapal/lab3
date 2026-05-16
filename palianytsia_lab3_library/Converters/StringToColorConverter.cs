using System.Globalization;

namespace palianytsia_lab3_library.Converters;

public class StringToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var status = value as string;
        return status switch
        {
            "Available" => Colors.Green,
            "Borrowed" => Colors.Orange,
            "Lost" => Colors.Red,
            "Reserved" => Colors.Blue,
            _ => Colors.Gray
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
