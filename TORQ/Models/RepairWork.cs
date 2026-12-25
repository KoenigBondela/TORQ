namespace TORQ.Models;

// Minimal work item stored as part of a repair order.
public class RepairWork
{
    public int Id { get; set; }
    public int RepairOrderId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
