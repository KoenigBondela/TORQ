using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using TORQ.Models;

namespace TORQ.Converters;

public class StatusToBackgroundConverter : IValueConverter
{
    private static readonly SolidColorBrush Accepted = CreateBrush("#E3EEFF");
    private static readonly SolidColorBrush Diagnostics = CreateBrush("#EFE6FF");
    private static readonly SolidColorBrush WaitingApproval = CreateBrush("#FFF2D9");
    private static readonly SolidColorBrush WaitingParts = CreateBrush("#FDE8E8");
    private static readonly SolidColorBrush Repair = CreateBrush("#FFF1DC");
    private static readonly SolidColorBrush Checking = CreateBrush("#E0F5F5");
    private static readonly SolidColorBrush Ready = CreateBrush("#E3F8E9");

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Принят => Accepted,
                OrderStatus.Диагностика => Diagnostics,
                OrderStatus.ОжиданиеСогласования => WaitingApproval,
                OrderStatus.ОжиданиеЗапчастей => WaitingParts,
                OrderStatus.Ремонт => Repair,
                OrderStatus.Проверка => Checking,
                OrderStatus.Готов => Ready,
                _ => Brushes.LightGray
            };
        }

        return Brushes.Transparent;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;

    private static SolidColorBrush CreateBrush(string hex)
    {
        var brush = (SolidColorBrush)new BrushConverter().ConvertFromString(hex)!;
        brush.Freeze();
        return brush;
    }
}

public class StatusToForegroundConverter : IValueConverter
{
    private static readonly SolidColorBrush Accepted = CreateBrush("#2563EB");
    private static readonly SolidColorBrush Diagnostics = CreateBrush("#7C3AED");
    private static readonly SolidColorBrush WaitingApproval = CreateBrush("#D97706");
    private static readonly SolidColorBrush WaitingParts = CreateBrush("#DC2626");
    private static readonly SolidColorBrush Repair = CreateBrush("#EA8C1B");
    private static readonly SolidColorBrush Checking = CreateBrush("#0E7490");
    private static readonly SolidColorBrush Ready = CreateBrush("#16A34A");

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Принят => Accepted,
                OrderStatus.Диагностика => Diagnostics,
                OrderStatus.ОжиданиеСогласования => WaitingApproval,
                OrderStatus.ОжиданиеЗапчастей => WaitingParts,
                OrderStatus.Ремонт => Repair,
                OrderStatus.Проверка => Checking,
                OrderStatus.Готов => Ready,
                _ => Brushes.DimGray
            };
        }

        return Brushes.DimGray;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;

    private static SolidColorBrush CreateBrush(string hex)
    {
        var brush = (SolidColorBrush)new BrushConverter().ConvertFromString(hex)!;
        brush.Freeze();
        return brush;
    }
}

public class StatusToTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is OrderStatus status ? status.ToRussian() : string.Empty;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}
