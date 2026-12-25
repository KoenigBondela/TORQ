namespace TORQ.Models;

// Placeholder entity: contains only the minimal fields needed to link an order to a client.
public class Client
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    public override string ToString() => FullName;
}
