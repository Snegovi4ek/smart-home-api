using Microsoft.EntityFrameworkCore;
using rut_smart_home.net.api;
using rut_smart_home.net.database;
using rut_smart_home.net.dto;
using rut_smart_home.net.interfaces;
using rut_smart_home.net.services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "RUT Smart Home API",
        Version = "v1",
        Description = "Дома, комнаты, датчики, устройства, показания."
    });
});

var connectionString = builder.Configuration.GetConnectionString("Postgres")
    ?? throw new InvalidOperationException("ConnectionStrings:Postgres is required.");

builder.Services.AddDbContext<SmartHomeDbContext>(options => options.UseNpgsql(connectionString));

builder.Services.AddScoped<IHomeService, HomeService>();
builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<ISensorService, SensorService>();
builder.Services.AddScoped<IDeviceService, DeviceService>();
builder.Services.AddScoped<IReadingService, ReadingService>();
builder.Services.AddScoped<IMapper, Mapper>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<SmartHomeDbContext>();
    await db.Database.EnsureCreatedAsync();

    var reseed = app.Configuration.GetValue("DevSeed:ReplaceAllDataOnStartup", false);
    var readings = scope.ServiceProvider.GetRequiredService<IReadingService>();
    await DevDataSeeder.ApplyAsync(db, readings, reseed);

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "RUT Smart Home API v1");
        options.RoutePrefix = "swagger";
    });
}

var api = app.MapGroup("/api");
api.MapHomesEndpoints();
api.MapRoomsEndpoints();
api.MapDevicesEndpoints();
api.MapReadingsEndpoints();

app.MapGet("/", () => Results.Ok(new
{
    message = "RUT Smart Home API. Ресурсы: /api/homes, /api/rooms, /api/devices/sensors, /api/devices/equipment, /api/readings. Сводка: GET /api/readings/sensors/{sensorId}/summary. Демо-данные: README и DevSeed в appsettings.Development.json."
}));

await app.RunAsync();
