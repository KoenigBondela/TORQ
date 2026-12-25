using System.Globalization;
using System.Windows.Data;
using TORQ.Models;

namespace TORQ.Converters;

public class CurrencyConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is decimal amount)
            return amount == 0 ? "—" : RepairOrder.FormatMoney(amount);

        return "—";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}
