using TORQ.Models;

namespace TORQ.Services;

/// <summary>
/// Business logic of the "Repair order management" functional block:
/// creation, editing, search, filtering, status changes and validation.
/// </summary>
public class RepairOrderService
{
    private readonly RepairOrderRepository _repository;

    public RepairOrderService(RepairOrderRepository repository)
    {
        _repository = repository;
    }

    public List<RepairOrder> GetOrders(string? search = null, OrderStatus? status = null)
    {
        IEnumerable<RepairOrder> orders = _repository.GetAll();

        if (status.HasValue)
            orders = orders.Where(o => o.Status == status.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var query = search.Trim();
            orders = orders.Where(o =>
                Contains(o.OrderNumber, query) ||
                Contains(o.NumberDisplay, query) ||
                Contains(o.Client?.FullName, query) ||
                Contains(o.Client?.Phone, query) ||
                Contains(o.Vehicle?.BrandModel, query) ||
                Contains(o.Vehicle?.LicensePlate, query) ||
                Contains(o.Vehicle?.Vin, query) ||
                Contains(o.Mechanic?.FullName, query) ||
                Contains(o.FaultDescription, query));
        }

        return orders.ToList();
    }

    public RepairOrder? GetOrder(int id) => _repository.GetById(id);

    public List<Client> GetClients() => _repository.GetClients();

    public List<Vehicle> GetVehicles() => _repository.GetVehicles();

    public List<Mechanic> GetMechanics() => _repository.GetMechanics();

    public int GetNextOrderNumber() => _repository.GetNextOrderNumber();

    /// <summary>
    /// Validates order data. Returns an error message or null when the order is valid.
    /// </summary>
    public string? ValidateOrder(RepairOrder order, bool isNew)
    {
        if (order.ClientId <= 0)
            return "Выберите клиента.";

        if (order.VehicleId <= 0)
            return "Выберите автомобиль.";

        if (order.MechanicId <= 0)
            return "Выберите ответственного механика.";

        if (string.IsNullOrWhiteSpace(order.FaultDescription))
            return "Введите описание неисправности.";

        if (order.CreatedDate == default)
            return "Укажите дату создания заказа.";

        if (order.PlannedEndDate == default)
            return "Укажите планируемую дату завершения.";

        if (order.PlannedEndDate.Date < order.CreatedDate.Date)
            return "Планируемая дата завершения не может быть раньше даты создания.";

        if (order.TotalCost < 0)
            return "Стоимость ремонта не может быть отрицательной.";

        if (order.Works.Any(w => string.IsNullOrWhiteSpace(w.Name)))
            return "У каждой ремонтной работы должно быть наименование.";

        if (order.Works.Any(w => w.Price < 0))
            return "Стоимость работы не может быть отрицательной.";

        var clients = _repository.GetClients();
        if (clients.All(c => c.Id != order.ClientId))
            return "Выбранный клиент не найден.";

        var vehicles = _repository.GetVehicles();
        var vehicle = vehicles.FirstOrDefault(v => v.Id == order.VehicleId);
        if (vehicle == null)
            return "Выбранный автомобиль не найден.";

        if (vehicle.ClientId != order.ClientId)
            return "Выбранный автомобиль не принадлежит выбранному клиенту.";

        var mechanics = _repository.GetMechanics();
        if (mechanics.All(m => m.Id != order.MechanicId))
            return "Выбранный механик не найден.";

        if (isNew)
        {
            if (string.IsNullOrWhiteSpace(order.OrderNumber))
                order.OrderNumber = _repository.GetNextOrderNumber().ToString();

            if (_repository.OrderNumberExists(order.OrderNumber))
                return "Заказ с таким номером уже существует.";
        }
        else
        {
            if (string.IsNullOrWhiteSpace(order.OrderNumber))
                return "Не указан номер заказа.";

            if (_repository.OrderNumberExists(order.OrderNumber, order.Id))
                return "Заказ с таким номером уже существует.";

            if (_repository.GetById(order.Id) == null)
                return "Редактируемый заказ не найден.";
        }

        return null;
    }

    public RepairOrder CreateOrder(RepairOrder order)
    {
        order.OrderNumber = _repository.GetNextOrderNumber().ToString();
        Normalize(order);

        var error = ValidateOrder(order, isNew: true);
        if (error != null)
            throw new InvalidOperationException(error);

        var id = _repository.Add(order);
        return _repository.GetById(id) ?? throw new InvalidOperationException("Не удалось сохранить заказ.");
    }

    public RepairOrder UpdateOrder(RepairOrder order)
    {
        Normalize(order);

        var error = ValidateOrder(order, isNew: false);
        if (error != null)
            throw new InvalidOperationException(error);

        _repository.Update(order);
        return _repository.GetById(order.Id) ?? throw new InvalidOperationException("Не удалось сохранить заказ.");
    }

    public RepairOrder ChangeStatus(int orderId, OrderStatus newStatus)
    {
        _ = _repository.GetById(orderId) ?? throw new InvalidOperationException("Заказ не найден.");
        _repository.UpdateStatus(orderId, newStatus);
        return _repository.GetById(orderId) ?? throw new InvalidOperationException("Заказ не найден.");
    }

    public void DeleteOrder(int orderId) => _repository.Delete(orderId);

    private static void Normalize(RepairOrder order)
    {
        order.FaultDescription = order.FaultDescription.Trim();
        order.TotalCost = Math.Round(order.TotalCost, 2);

        foreach (var work in order.Works)
        {
            work.Name = work.Name.Trim();
            work.Price = Math.Round(work.Price, 2);
        }
    }

    private static bool Contains(string? source, string value) =>
        !string.IsNullOrEmpty(source) && source.Contains(value, StringComparison.OrdinalIgnoreCase);
}
