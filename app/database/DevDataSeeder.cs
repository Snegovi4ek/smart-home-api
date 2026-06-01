using Microsoft.EntityFrameworkCore;
using rut_smart_home.net.dto.request;
using rut_smart_home.net.interfaces;
using rut_smart_home.net.model;

namespace rut_smart_home.net.database;

public static class DevDataSeeder
{
    public static async Task ApplyAsync(SmartHomeDbContext db, IReadingService readings, bool replaceAllDataOnStartup)
    {
        if (!replaceAllDataOnStartup && await db.Homes.AnyAsync())
        {
            return;
        }

        if (replaceAllDataOnStartup)
        {
            await ClearAsync(db);
        }

        if (await db.Homes.AnyAsync())
        {
            return;
        }

        SeedStaticEntities(db);
        await db.SaveChangesAsync();

        await readings.CreateAsync(new CreateReadingRequest { SensorId = SeededDemoIds.SensorKitchenTemp, Value = 26m });
        await readings.CreateAsync(new CreateReadingRequest { SensorId = SeededDemoIds.SensorBedroomHumidity, Value = 30m });
        await readings.CreateAsync(new CreateReadingRequest { SensorId = SeededDemoIds.SensorKitchenTemp, Value = 22m });
    }

    private static async Task ClearAsync(SmartHomeDbContext db)
    {
        db.Readings.RemoveRange(await db.Readings.ToListAsync());
        db.Devices.RemoveRange(await db.Devices.ToListAsync());
        db.Sensors.RemoveRange(await db.Sensors.ToListAsync());
        db.Rooms.RemoveRange(await db.Rooms.ToListAsync());
        db.Homes.RemoveRange(await db.Homes.ToListAsync());
        await db.SaveChangesAsync();
    }

    private static void SeedStaticEntities(SmartHomeDbContext db)
    {
        db.Homes.AddRange(
            new Home
            {
                Id = SeededDemoIds.HomeTurgeniev,
                Name = "Квартира, ул. Тургенева, 8",
                Description = "Двухкомнатная, третий этаж, тёплый контур."
            },
            new Home
            {
                Id = SeededDemoIds.HomeSntLesnaya,
                Name = "Дом, СНТ «Лесная поляна»",
                Description = "Каркасный дом 110 м², отопление электрическое."
            },
            new Home
            {
                Id = SeededDemoIds.HomeCityNorth,
                Name = "Апартаменты «Сити-север», корп. B",
                Description = "Студия 34 м², панорамные окна на север."
            });

        db.Rooms.AddRange(
            new Room { Id = SeededDemoIds.RoomKitchen, HomeId = SeededDemoIds.HomeTurgeniev, Name = "Кухня-гостиная", Floor = 3 },
            new Room { Id = SeededDemoIds.RoomBedroom, HomeId = SeededDemoIds.HomeSntLesnaya, Name = "Спальня", Floor = 2 },
            new Room { Id = SeededDemoIds.RoomOffice, HomeId = SeededDemoIds.HomeCityNorth, Name = "Кабинет", Floor = 12 });

        db.Sensors.AddRange(
            new Sensor
            {
                Id = SeededDemoIds.SensorKitchenTemp,
                RoomId = SeededDemoIds.RoomKitchen,
                Name = "Температура (кухня)",
                Kind = "temperature",
                Unit = "°C"
            },
            new Sensor
            {
                Id = SeededDemoIds.SensorBedroomHumidity,
                RoomId = SeededDemoIds.RoomBedroom,
                Name = "Влажность (спальня)",
                Kind = "humidity",
                Unit = "%"
            },
            new Sensor
            {
                Id = SeededDemoIds.SensorOfficeTemp,
                RoomId = SeededDemoIds.RoomOffice,
                Name = "Температура (кабинет)",
                Kind = "temperature",
                Unit = "°C"
            });

        db.Devices.AddRange(
            new Device
            {
                Id = SeededDemoIds.DeviceKitchenAc,
                RoomId = SeededDemoIds.RoomKitchen,
                Name = "Сплит-система кухня",
                Kind = "ac",
                IsOn = false,
                PowerWatts = 2400
            },
            new Device
            {
                Id = SeededDemoIds.DeviceBedroomHumidifier,
                RoomId = SeededDemoIds.RoomBedroom,
                Name = "Ультразвуковой увлажнитель",
                Kind = "humidifier",
                IsOn = false,
                PowerWatts = 25
            },
            new Device
            {
                Id = SeededDemoIds.DeviceOfficeAc,
                RoomId = SeededDemoIds.RoomOffice,
                Name = "Кондиционер кабинет",
                Kind = "ac",
                IsOn = false,
                PowerWatts = 1800
            });
    }
}
