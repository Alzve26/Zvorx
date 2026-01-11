using Microsoft.EntityFrameworkCore;
using Zvorx.Domain.Entities;
using Zvorx.Domain.Enums;

namespace Zvorx.Infrastructure.Data;

public static class SeedData
{
    public static async Task InitializeAsync(ApplicationDbContext context)
    {
        // Проверяем, есть ли уже данные
        if (await context.Vehicles.AnyAsync())
            return;

        // Создаем клиентов
        var client1 = new Client {
            Title = "ООО 'ГрузовичкоФ'",
            ContactPerson = "Иван Петров",
            Phone = "+7 (495) 123-45-67",
            Email = "info@gruzovichkof.ru",
            Type = ClientType.Company
        };

        var client2 = new Client {
            Title = "ИП Сидоров А.В.",
            ContactPerson = "Алексей Сидоров",
            Phone = "+7 (916) 765-43-21",
            Email = "sidorov@mail.ru",
            Type = ClientType.Entrepreneur
        };

        await context.Clients.AddRangeAsync(client1, client2);

        // Создаем водителей
        var driver1 = new Driver {
            Title = "Водитель 1",
            FullName = "Сергей Иванов",
            Phone = "+7 (915) 111-22-33",
            DriverLicense = "77AA123456",
            LicenseCategories = "B,C",
            LicenseExpiry = DateTime.Now.AddYears(3)
        };

        var driver2 = new Driver {
            Title = "Водитель 2",
            FullName = "Петр Сидоров",
            Phone = "+7 (916) 444-55-66",
            DriverLicense = "77BB654321",
            LicenseCategories = "C,CE",
            LicenseExpiry = DateTime.Now.AddYears(2)
        };

        await context.Drivers.AddRangeAsync(driver1, driver2);

        // Сохраняем чтобы получить Id
        await context.SaveChangesAsync();

        // Создаем транспорт
        var vehicle1 = new Vehicle {
            Title = "Грузовик 1",
            LicensePlate = "А123АА777",
            Model = "Volvo FH16",
            Capacity = 20,
            Volume = 82,
            BodyType = "Тент",
            Year = 2020,
            Status = VehicleStatus.Active
        };

        var vehicle2 = new Vehicle {
            Title = "Грузовик 2",
            LicensePlate = "В456ВВ777",
            Model = "MAN TGX",
            Capacity = 18,
            Volume = 76,
            BodyType = "Рефрижератор",
            Year = 2021,
            Status = VehicleStatus.Active
        };

        await context.Vehicles.AddRangeAsync(vehicle1, vehicle2);
        await context.SaveChangesAsync();

        // Связываем водителей с транспортом
        vehicle1.Drivers.Add(driver1);
        vehicle2.Drivers.Add(driver2);
        await context.SaveChangesAsync();

        // Создаем заказы
        var orders = new List<Order>
        {
            new() {
                Title = "Заказ #001",
                RouteFrom = "Москва",
                RouteTo = "Санкт-Петербург",
                Weight = 15.5m,
                CargoVolume = 60m,
                CargoType = "Бытовая техника",
                Price = 45000,
                LoadingDate = DateTime.Now.AddDays(1),
                DeliveryDate = DateTime.Now.AddDays(3),
                ClientId = client1.Id,
                VehicleId = vehicle1.Id,
                Status = OrderStatus.Confirmed
            },
            new() {
                Title = "Заказ #002",
                RouteFrom = "Казань",
                RouteTo = "Екатеринбург",
                Weight = 12m,
                CargoVolume = 45m,
                CargoType = "Продукты питания",
                Price = 38000,
                LoadingDate = DateTime.Now.AddDays(2),
                DeliveryDate = DateTime.Now.AddDays(4),
                ClientId = client2.Id,
                VehicleId = vehicle2.Id,
                Status = OrderStatus.Created
            }
        };

        await context.Orders.AddRangeAsync(orders);
        await context.SaveChangesAsync();

        Console.WriteLine("База данных успешно заполнена тестовыми данными!");
    }
}