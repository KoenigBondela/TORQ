using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace TORQ.Models;

/// <summary>
/// Repair order — the main entity of the "Repair order management" functional block.
/// </summary>
public class RepairOrder
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;

    public int ClientId { get; set; }
    public Client? Client { get; set; }

    public int VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }

    public string FaultDescription { get; set; } = string.Empty;

    public List<RepairWork> Works { get; set; } = new();

    public decimal TotalCost { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime PlannedEndDate { get; set; }

    public int MechanicId { get; set; }
    public Mechanic? Mechanic { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Принят;

    [NotMapped]
    public string NumberDisplay => $"№ {OrderNumber}";

    [NotMapped]
    public string StatusDisplay => Status.ToRussian();

    [NotMapped]
    public string ClientName => Client?.FullName ?? "—";

    [NotMapped]
    public string VehicleDisplay => Vehicle == null ? "—" : $"{Vehicle.BrandModel}, {Vehicle.Year} г.";

    [NotMapped]
    public string MechanicName => Mechanic?.FullName ?? "Не назначен";

    [NotMapped]
    public decimal WorksTotal => Works.Sum(w => w.Price);

    [NotMapped]
    public string TotalCostDisplay => TotalCost > 0 ? FormatMoney(TotalCost) : "—";

    public static string FormatMoney(decimal value)
    {
        var format = value == decimal.Truncate(value) ? "N0" : "N2";
        return value.ToString(format, CultureInfo.GetCultureInfo("ru-RU")) + " ₽";
    }
}
