using System.ComponentModel.DataAnnotations.Schema;

namespace TORQ.Models;

// Placeholder entity: contains only the minimal fields needed to link an order to a vehicle.
public class Vehicle
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public string BrandModel { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Vin { get; set; } = string.Empty;
    public string LicensePlate { get; set; } = string.Empty;

    [NotMapped]
    public string DisplayName => $"{BrandModel}, {Year} г. · {LicensePlate}";

    public override string ToString() => DisplayName;
}
