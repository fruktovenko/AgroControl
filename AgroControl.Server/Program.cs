
using AgroControl.Server.Models;

var builder = WebApplication.CreateBuilder(args);

var serverUrl = builder.Configuration["Server:Url"] ?? "http://0.0.0.0:5000";
var deviceTimeoutSeconds = builder.Configuration.GetValue<int?>("Server:DeviceTimeoutSeconds") ?? 5;

builder.WebHost.UseUrls(serverUrl);

var app = builder.Build();

var sync = new object();
var sensorState = new SensorData();
var commands = new DeviceCommands();

app.MapGet("/", () => Results.Content("""
    <!doctype html>
    <html lang="ru">
    <head>
        <meta charset="utf-8">
        <meta name="viewport" content="width=device-width, initial-scale=1">
        <title>AgroControl Server</title>
    </head>
    <body style="font-family:Arial,sans-serif;max-width:680px;margin:40px auto;padding:0 16px;line-height:1.5">
        <h1>AgroControl Server</h1>
        <p>Сервер запущен.</p>
        <ul>
            <li><a href="/api/health">Состояние сервера</a></li>
            <li><a href="/api/state">Последние показания ESP32</a></li>
            <li><a href="/api/commands">Текущие команды для ESP32</a></li>
        </ul>
    </body>
    </html>
    """, "text/html; charset=utf-8"));

app.MapGet("/api/health", () => Results.Ok(new
{
    status = "online",
    server = "AgroControl.Server",
    time = DateTimeOffset.UtcNow
}));

app.MapGet("/api/state", () =>
{
    lock (sync)
    {
        var result = sensorState.Copy();

        result.Connected = result.LastUpdate is not null &&
            DateTimeOffset.UtcNow - result.LastUpdate.Value <=
            TimeSpan.FromSeconds(deviceTimeoutSeconds);

        return Results.Ok(result);
    }
});

app.MapPost("/api/state", (SensorData incoming) =>
{
    lock (sync)
    {
        sensorState = incoming.Copy();
        sensorState.LastUpdate = DateTimeOffset.UtcNow;
        sensorState.Connected = true;

        if (sensorState.LampBrightness.HasValue)
            sensorState.LampBrightness =
                Math.Clamp(sensorState.LampBrightness.Value, 0, 100);

        return Results.Ok(new
        {
            success = true,
            receivedAt = sensorState.LastUpdate
        });
    }
});

app.MapGet("/api/commands", () =>
{
    lock (sync)
        return Results.Ok(commands.Copy());
});

app.MapPost("/api/pump", (int on) =>
{
    lock (sync)
    {
        commands.PumpOn = on != 0;
        return Results.Ok(commands.Copy());
    }
});

app.MapPost("/api/lamp", (int on, int? brightness) =>
{
    lock (sync)
    {
        commands.LampOn = on != 0;

        if (brightness.HasValue)
            commands.LampBrightness = Math.Clamp(brightness.Value, 0, 100);

        return Results.Ok(commands.Copy());
    }
});

app.MapPost("/api/lamp/brightness", (int value) =>
{
    lock (sync)
    {
        commands.LampBrightness = Math.Clamp(value, 0, 100);
        return Results.Ok(commands.Copy());
    }
});

app.Run();
