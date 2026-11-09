using AgroControl._services_;

namespace AgroControl;

public partial class MainPage : ContentPage
{
    private readonly SensorSimulator simulator = new();

    public MainPage()
    {
        InitializeComponent();

        UpdateInterface();

        // Обновляем показания каждые 2 секунды
        Dispatcher.StartTimer(TimeSpan.FromSeconds(2), () =>
        {
            simulator.Update();
            UpdateInterface();

            return true;
        });
    }

    private void OnPumpClicked(object? sender, EventArgs e)
    {
        // Переключаем состояние насоса
        if (!simulator.IsPumpOn && simulator.WaterLevel <= 0)
        {
            DisplayAlert("Нет воды", "Заполните резервуар.", "OK");
            return;
        }

        simulator.IsPumpOn = !simulator.IsPumpOn;

        UpdateInterface();
    }

    private void UpdateInterface()
    {
        TemperatureLabel.Text = $"{simulator.Temperature:F1} °C";
        AirHumidityLabel.Text = $"{simulator.AirHumidity:F1} %";
        SoilMoistureLabel.Text = $"{simulator.SoilMoisture:F1} %";
        WaterLevelLabel.Text = $"{simulator.WaterLevel:F1} %";
        SoilPhLabel.Text = $"{simulator.SoilPh:F1}";

        if (simulator.IsPumpOn)
        {
            PumpStatusLabel.Text = "Насос работает";
            PumpStatusLabel.TextColor = Color.FromArgb("#65C879");

            PumpButton.Text = "Выключить полив";
            PumpButton.BackgroundColor = Color.FromArgb("#A04444");
        }
        else
        {
            PumpStatusLabel.Text = "Насос выключен";
            PumpStatusLabel.TextColor = Color.FromArgb("#A9B9AA");

            PumpButton.Text = "Включить полив";
            PumpButton.BackgroundColor = Color.FromArgb("#347A46");
        }
    }
}