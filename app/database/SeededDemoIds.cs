namespace rut_smart_home.net.database;

public static class SeededDemoIds
{
    public static readonly Guid HomeTurgeniev = new("11111111-1111-1111-1111-111111111101");
    public static readonly Guid HomeSntLesnaya = new("11111111-1111-1111-1111-111111111102");
    public static readonly Guid HomeCityNorth = new("11111111-1111-1111-1111-111111111103");

    public static readonly Guid RoomKitchen = new("22222222-2222-2222-2222-222222222201");
    public static readonly Guid RoomBedroom = new("22222222-2222-2222-2222-222222222202");
    public static readonly Guid RoomOffice = new("22222222-2222-2222-2222-222222222203");

    public static readonly Guid SensorKitchenTemp = new("33333333-3333-3333-3333-333333333301");
    public static readonly Guid SensorBedroomHumidity = new("33333333-3333-3333-3333-333333333302");
    public static readonly Guid SensorOfficeTemp = new("33333333-3333-3333-3333-333333333303");

    public static readonly Guid DeviceKitchenAc = new("44444444-4444-4444-4444-444444444401");
    public static readonly Guid DeviceBedroomHumidifier = new("44444444-4444-4444-4444-444444444402");
    public static readonly Guid DeviceOfficeAc = new("44444444-4444-4444-4444-444444444403");
}
