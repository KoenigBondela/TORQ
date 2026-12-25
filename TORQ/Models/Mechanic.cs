namespace TORQ.Models;

// Placeholder entity: contains only the minimal fields needed to assign a mechanic to an order.
public class Mechanic
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;

    public override string ToString() => FullName;
}
