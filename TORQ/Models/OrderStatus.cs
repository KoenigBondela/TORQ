namespace TORQ.Models;

/// <summary>
/// Repair order lifecycle statuses.
/// </summary>
public enum OrderStatus
{
    Принят = 0,
    Диагностика = 1,
    ОжиданиеСогласования = 2,
    ОжиданиеЗапчастей = 3,
    Ремонт = 4,
    Проверка = 5,
    Готов = 6
}

public static class OrderStatusExtensions
{
    public static readonly IReadOnlyList<OrderStatus> AllStatuses = Enum.GetValues<OrderStatus>();

    public static string ToRussian(this OrderStatus status) => status switch
    {
        OrderStatus.Принят => "Принят",
        OrderStatus.Диагностика => "Диагностика",
        OrderStatus.ОжиданиеСогласования => "Ожидание согласования",
        OrderStatus.ОжиданиеЗапчастей => "Ожидание запчастей",
        OrderStatus.Ремонт => "Ремонт",
        OrderStatus.Проверка => "Проверка",
        OrderStatus.Готов => "Готов",
        _ => status.ToString()
    };

    public static bool TryParseRussian(string? text, out OrderStatus status)
    {
        if (!string.IsNullOrWhiteSpace(text))
        {
            foreach (var item in AllStatuses)
            {
                if (string.Equals(item.ToRussian(), text.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    status = item;
                    return true;
                }
            }

            if (Enum.TryParse(text.Trim(), ignoreCase: true, out status))
                return true;
        }

        status = default;
        return false;
    }
}
