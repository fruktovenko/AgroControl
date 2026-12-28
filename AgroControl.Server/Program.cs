var builder = WebApplication.CreateBuilder(args);

// Создаём веб-приложение
var app = builder.Build();

// Разрешаем HTTP-запросы из локальной сети
app.Urls.Add("http://0.0.0.0:5000");

// Главная страница
app.MapGet("/", () =>
    Results.Content(
        """
        <!DOCTYPE html>
        <html lang="ru">
        <head>
            <meta charset="UTF-8">
            <title>AgroControl Server</title>
        </head>
        <body>
            <h1>AgroControl Server</h1>
            <p>Сервер успешно запущен!</p>
            <p>Ожидание подключения ESP32.</p>
        </body>
        </html>
        """,
        "text/html"
    )
);

// Проверка состояния сервера
app.MapGet("/api/health", () => Results.Ok(new
{
    status = "online",
    server = "AgroControl.Server",
    time = DateTime.Now
}));

app.Run();