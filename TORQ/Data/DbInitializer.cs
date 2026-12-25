using TORQ.Models;

namespace TORQ.Data;

/// <summary>
/// Creates the SQLite database on first launch and fills it with linked demo data.
/// </summary>
public static class DbInitializer
{
    public static void Initialize()
    {
        using var db = new TorqDbContext();
        db.Database.EnsureCreated();

        if (db.Clients.Any() || db.RepairOrders.Any())
            return;

        var clients = new List<Client>
        {
            new() { FullName = "Алексей Петров", Phone = "+7 (900) 123-45-67" },
            new() { FullName = "Мария Соколова", Phone = "+7 (900) 234-56-78" },
            new() { FullName = "Дмитрий Орлов", Phone = "+7 (900) 345-67-89" },
            new() { FullName = "Елена Волкова", Phone = "+7 (900) 456-78-90" },
            new() { FullName = "Сергей Лебедев", Phone = "+7 (900) 567-89-01" },
            new() { FullName = "Ольга Миронова", Phone = "+7 (900) 678-90-12" },
            new() { FullName = "Алексей Смирнов", Phone = "+7 (900) 789-01-23" }
        };
        db.Clients.AddRange(clients);
        db.SaveChanges();

        var vehicles = new List<Vehicle>
        {
            new() { ClientId = clients[0].Id, BrandModel = "Toyota Camry", Year = 2021, Vin = "XW7BF4FK70S123456", LicensePlate = "А123ВС 797" },
            new() { ClientId = clients[1].Id, BrandModel = "Kia Rio", Year = 2020, Vin = "Z94CB41AAER123456", LicensePlate = "К456ОР 777" },
            new() { ClientId = clients[2].Id, BrandModel = "Volkswagen Polo", Year = 2019, Vin = "XW8ZZZ61ZKG123456", LicensePlate = "Х789ТМ 799" },
            new() { ClientId = clients[3].Id, BrandModel = "Hyundai Solaris", Year = 2022, Vin = "Z94K241BBMR123456", LicensePlate = "О321КЕ 777" },
            new() { ClientId = clients[4].Id, BrandModel = "Skoda Octavia", Year = 2018, Vin = "TMBAG7NE0J0123456", LicensePlate = "Е654АН 197" },
            new() { ClientId = clients[5].Id, BrandModel = "Lada Vesta", Year = 2023, Vin = "XTAGFL110PY123456", LicensePlate = "М987СТ 177" },
            new() { ClientId = clients[6].Id, BrandModel = "Kia Rio", Year = 2018, Vin = "XWEJP413BJ0012345", LicensePlate = "К 456 ОР 777" }
        };
        db.Vehicles.AddRange(vehicles);
        db.SaveChanges();

        var mechanics = new List<Mechanic>
        {
            new() { FullName = "Андрей Кузнецов", Specialization = "Диагностика и ходовая часть" },
            new() { FullName = "Павел Смирнов", Specialization = "Электрика и электроника" },
            new() { FullName = "Иван Морозов", Specialization = "Двигатель и трансмиссия" },
            new() { FullName = "Николай Фёдоров", Specialization = "Кузовной ремонт" },
            new() { FullName = "Артём Васильев", Specialization = "ТО и регламентные работы" },
            new() { FullName = "Роман Зайцев", Specialization = "Универсальный механик" }
        };
        db.Mechanics.AddRange(mechanics);
        db.SaveChanges();

        var today = DateTime.Today;

        var orders = new List<RepairOrder>
        {
            new()
            {
                OrderNumber = "2481",
                ClientId = clients[0].Id,
                VehicleId = vehicles[0].Id,
                MechanicId = mechanics[0].Id,
                Status = OrderStatus.Ремонт,
                CreatedDate = today.AddDays(-1),
                PlannedEndDate = today.AddDays(2),
                TotalCost = 18400,
                FaultDescription = "Стук в передней подвеске при проезде неровностей, требуется замена амортизаторов и сайлентблоков.",
                Works = new List<RepairWork>
                {
                    new() { Name = "Диагностика подвески", Price = 1500 },
                    new() { Name = "Замена амортизаторов (2 шт.)", Price = 8400 },
                    new() { Name = "Замена сайлентблоков", Price = 5700 },
                    new() { Name = "Развал-схождение", Price = 2800 }
                }
            },
            new()
            {
                OrderNumber = "2482",
                ClientId = clients[1].Id,
                VehicleId = vehicles[1].Id,
                MechanicId = mechanics[1].Id,
                Status = OrderStatus.Диагностика,
                CreatedDate = today,
                PlannedEndDate = today.AddDays(1),
                TotalCost = 2500,
                FaultDescription = "Периодически загорается индикатор Check Engine, требуется компьютерная диагностика.",
                Works = new List<RepairWork>
                {
                    new() { Name = "Компьютерная диагностика", Price = 2500 }
                }
            },
            new()
            {
                OrderNumber = "2483",
                ClientId = clients[2].Id,
                VehicleId = vehicles[2].Id,
                MechanicId = mechanics[2].Id,
                Status = OrderStatus.ОжиданиеЗапчастей,
                CreatedDate = today.AddDays(-2),
                PlannedEndDate = today.AddDays(4),
                TotalCost = 32900,
                FaultDescription = "Повышенный расход масла и шум в области ГБЦ, требуется ремонт головки блока цилиндров.",
                Works = new List<RepairWork>
                {
                    new() { Name = "Диагностика двигателя", Price = 2000 },
                    new() { Name = "Ремонт ГБЦ", Price = 18000 },
                    new() { Name = "Замена ремня ГРМ", Price = 6500 },
                    new() { Name = "Замена помпы", Price = 6400 }
                }
            },
            new()
            {
                OrderNumber = "2484",
                ClientId = clients[3].Id,
                VehicleId = vehicles[3].Id,
                MechanicId = mechanics[3].Id,
                Status = OrderStatus.Принят,
                CreatedDate = today,
                PlannedEndDate = today.AddDays(3),
                TotalCost = 0,
                FaultDescription = "Плановый осмотр после попадания в ДТП: повреждены передний бампер и капот."
            },
            new()
            {
                OrderNumber = "2485",
                ClientId = clients[4].Id,
                VehicleId = vehicles[4].Id,
                MechanicId = mechanics[4].Id,
                Status = OrderStatus.Готов,
                CreatedDate = today.AddDays(-3),
                PlannedEndDate = today.AddDays(-1),
                TotalCost = 14750,
                FaultDescription = "Плановое техническое обслуживание ТО-6, замена масла и фильтров, проверка тормозной системы.",
                Works = new List<RepairWork>
                {
                    new() { Name = "ТО-6 (замена масла и фильтров)", Price = 8750 },
                    new() { Name = "Замена тормозных колодок", Price = 4200 },
                    new() { Name = "Диагностика подвески", Price = 1800 }
                }
            },
            new()
            {
                OrderNumber = "2486",
                ClientId = clients[5].Id,
                VehicleId = vehicles[5].Id,
                MechanicId = mechanics[5].Id,
                Status = OrderStatus.Ремонт,
                CreatedDate = today.AddDays(-1),
                PlannedEndDate = today.AddDays(2),
                TotalCost = 9300,
                FaultDescription = "Пробуксовка сцепления при разгоне, требуется замена сцепления.",
                Works = new List<RepairWork>
                {
                    new() { Name = "Замена сцепления", Price = 6500 },
                    new() { Name = "Диагностика КПП", Price = 2800 }
                }
            },
            new()
            {
                OrderNumber = "2487",
                ClientId = clients[6].Id,
                VehicleId = vehicles[6].Id,
                MechanicId = mechanics[0].Id,
                Status = OrderStatus.ОжиданиеСогласования,
                CreatedDate = today,
                PlannedEndDate = today.AddDays(5),
                TotalCost = 12300,
                FaultDescription = "Стук в передней подвеске, требуется замена амортизаторов. Клиент ожидает согласования сметы.",
                Works = new List<RepairWork>
                {
                    new() { Name = "Диагностика подвески", Price = 1500 },
                    new() { Name = "Замена амортизаторов (2 шт.)", Price = 8400 },
                    new() { Name = "Развал-схождение", Price = 2400 }
                }
            },
            new()
            {
                OrderNumber = "2488",
                ClientId = clients[0].Id,
                VehicleId = vehicles[0].Id,
                MechanicId = mechanics[4].Id,
                Status = OrderStatus.Проверка,
                CreatedDate = today.AddDays(-2),
                PlannedEndDate = today,
                TotalCost = 5600,
                FaultDescription = "Замена масла в двигателе и проверка тормозной системы после ремонта.",
                Works = new List<RepairWork>
                {
                    new() { Name = "Замена масла и масляного фильтра", Price = 3500 },
                    new() { Name = "Проверка тормозной системы", Price = 2100 }
                }
            }
        };

        db.RepairOrders.AddRange(orders);
        db.SaveChanges();
    }
}
