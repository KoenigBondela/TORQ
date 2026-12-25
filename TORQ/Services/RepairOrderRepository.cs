using Microsoft.EntityFrameworkCore;
using TORQ.Data;
using TORQ.Models;

namespace TORQ.Services;

/// <summary>
/// Data access layer for repair orders. Talks to SQLite through EF Core.
/// </summary>
public class RepairOrderRepository
{
    private static IQueryable<RepairOrder> WithDetails(TorqDbContext db) =>
        db.RepairOrders
            .Include(o => o.Client)
            .Include(o => o.Vehicle)
            .Include(o => o.Mechanic)
            .Include(o => o.Works);

    public List<RepairOrder> GetAll()
    {
        using var db = new TorqDbContext();
        return WithDetails(db)
            .AsNoTracking()
            .OrderByDescending(o => o.CreatedDate)
            .ThenByDescending(o => o.Id)
            .ToList();
    }

    public RepairOrder? GetById(int id)
    {
        using var db = new TorqDbContext();
        return WithDetails(db)
            .AsNoTracking()
            .FirstOrDefault(o => o.Id == id);
    }

    public int Add(RepairOrder order)
    {
        using var db = new TorqDbContext();
        order.Id = 0;
        foreach (var work in order.Works)
        {
            work.Id = 0;
            work.RepairOrderId = 0;
        }

        db.RepairOrders.Add(order);
        db.SaveChanges();
        return order.Id;
    }

    public void Update(RepairOrder order)
    {
        using var db = new TorqDbContext();
        var existing = db.RepairOrders
            .Include(o => o.Works)
            .FirstOrDefault(o => o.Id == order.Id);

        if (existing == null)
            throw new InvalidOperationException("Редактируемый заказ не найден.");

        existing.OrderNumber = order.OrderNumber;
        existing.ClientId = order.ClientId;
        existing.VehicleId = order.VehicleId;
        existing.MechanicId = order.MechanicId;
        existing.FaultDescription = order.FaultDescription;
        existing.TotalCost = order.TotalCost;
        existing.CreatedDate = order.CreatedDate;
        existing.PlannedEndDate = order.PlannedEndDate;
        existing.Status = order.Status;

        db.RepairWorks.RemoveRange(existing.Works.ToList());
        existing.Works.Clear();

        foreach (var work in order.Works)
        {
            existing.Works.Add(new RepairWork
            {
                Name = work.Name,
                Price = work.Price
            });
        }

        db.SaveChanges();
    }

    public void UpdateStatus(int id, OrderStatus status)
    {
        using var db = new TorqDbContext();
        var existing = db.RepairOrders.FirstOrDefault(o => o.Id == id);
        if (existing == null)
            throw new InvalidOperationException("Заказ не найден.");

        existing.Status = status;
        db.SaveChanges();
    }

    public void Delete(int id)
    {
        using var db = new TorqDbContext();
        var existing = db.RepairOrders
            .Include(o => o.Works)
            .FirstOrDefault(o => o.Id == id);

        if (existing == null)
            return;

        db.RepairOrders.Remove(existing);
        db.SaveChanges();
    }

    public List<Client> GetClients()
    {
        using var db = new TorqDbContext();
        return db.Clients.AsNoTracking().OrderBy(c => c.FullName).ToList();
    }

    public List<Vehicle> GetVehicles()
    {
        using var db = new TorqDbContext();
        return db.Vehicles.AsNoTracking().OrderBy(v => v.BrandModel).ThenBy(v => v.Year).ToList();
    }

    public List<Mechanic> GetMechanics()
    {
        using var db = new TorqDbContext();
        return db.Mechanics.AsNoTracking().OrderBy(m => m.FullName).ToList();
    }

    public int GetNextOrderNumber()
    {
        using var db = new TorqDbContext();
        var numbers = db.RepairOrders.AsNoTracking().Select(o => o.OrderNumber).ToList();
        var max = 0;
        foreach (var number in numbers)
        {
            if (int.TryParse(number, out var value) && value > max)
                max = value;
        }

        return max == 0 ? 1001 : max + 1;
    }

    public bool OrderNumberExists(string orderNumber, int? excludeId = null)
    {
        using var db = new TorqDbContext();
        return db.RepairOrders.Any(o =>
            o.OrderNumber == orderNumber &&
            (excludeId == null || o.Id != excludeId));
    }
}
