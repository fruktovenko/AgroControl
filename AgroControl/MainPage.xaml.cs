using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Storage;
using System.Globalization;
using AgroControl._models_;
using AgroControl._services_;

namespace AgroControl;

public partial class MainPage : ContentPage
{
    private readonly SensorSimulator _simulator = new();
    private readonly AgroControlApiClient _apiClient = new();
    private bool _serverMode;
    private bool _refreshInProgress;
    private bool _updatingBrightnessFromState;
    private string _serverUrl = "http://192.168.137.1:5000";

    public MainPage()
    {
        InitializeComponent();
        _serverUrl = Preferences.Default.Get("server_url", _serverUrl);
        ServerUrlEntry.Text = _serverUrl;
        UpdateInterface(_simulator.ToSensorData());

        Dispatcher.StartTimer(TimeSpan.FromSeconds(1), () =>
        {
            _ = RefreshAsync();
            return true;
        });
    }

    private async Task RefreshAsync()
    {
        if (_refreshInProgress)
            return;

        _refreshInProgress = true;
        try
        {
            if (_serverMode)
            {
                var state = await _apiClient.GetStateAsync(_serverUrl);
                MainThread.BeginInvokeOnMainThread(() => UpdateInterface(state));
            }
            else
            {
                _simulator.Update();
                MainThread.BeginInvokeOnMainThread(() => UpdateInterface(_simulator.ToSensorData()));
            }
        }
        catch (Exception ex)
        {
            MainThread.BeginInvokeOnMainThread(() => SetConnectionStatus(false, $"Нет связи с сервером: {ex.Message}"));
        }
        finally
        {
            _refreshInProgress = false;
        }
    }

    private void UpdateInterface(SensorData state)
    {
        TemperatureLabel.Text = FormatValue(state.Temperature, "F1", " °C");
        AirHumidityLabel.Text = FormatValue(state.AirHumidity, "F1", " %");
        SoilMoistureLabel.Text = FormatValue(state.SoilMoisture, "F1", " %");

        MotionLabel.Text = state.Motion == true ? "Обнаружено" : "Нет";
        MotionLabel.TextColor = state.Motion == true
            ? Color.FromArgb("#E6BD69")
            : Color.FromArgb("#E4F0E5");

        SetPumpVisual(state.PumpOn == true);
        SetLampVisual(state.LampOn == true);

        if (state.LampBrightness.HasValue)
        {
            _updatingBrightnessFromState = true;
            var brightness = Math.Clamp(state.LampBrightness.Value, 0, 100);
            BrightnessSlider.Value = brightness;
            BrightnessLabel.Text = $"{brightness} %";
            _updatingBrightnessFromState = false;
        }

        if (_serverMode)
        {
            SetConnectionStatus(state.Connected, state.Connected
                ? "Связь с сервером установлена"
                : "ESP32 не передаёт данные");
            LastUpdateLabel.Text = state.LastUpdate.HasValue
                ? $"Последнее обновление: {state.LastUpdate.Value.ToLocalTime():HH:mm:ss}"
                : "Ожидание данных от ESP32…";
        }
        else
        {
            SetConnectionStatus(false, "Работа в режиме симулятора");
            LastUpdateLabel.Text = "Тестовые данные обновляются автоматически";
        }
    }

    private static string FormatValue(double? value, string format, string suffix) =>
        value.HasValue
            ? value.Value.ToString(format, CultureInfo.CurrentCulture) + suffix
            : "—" + suffix;

    private void SetConnectionStatus(bool connected, string message)
    {
        ConnectionIndicator.Fill = connected
            ? Color.FromArgb("#65C879")
            : (_serverMode ? Color.FromArgb("#C76B5B") : Color.FromArgb("#D6A64B"));
        ConnectionStatusLabel.Text = message;
        ConnectionStatusLabel.TextColor = connected
            ? Color.FromArgb("#B9E6BF")
            : (_serverMode ? Color.FromArgb("#E5A49A") : Color.FromArgb("#D8C18D"));
    }

    private void SetPumpVisual(bool isOn)
    {
        PumpStatusLabel.Text = isOn ? "Насос работает" : "Насос выключен";
        PumpStatusLabel.TextColor = isOn ? Color.FromArgb("#65C879") : Color.FromArgb("#A9B9AA");
        PumpButton.Text = isOn ? "Выключить полив" : "Включить полив";
        PumpButton.BackgroundColor = isOn ? Color.FromArgb("#A04444") : Color.FromArgb("#347A46");
    }

    private void SetLampVisual(bool isOn)
    {
        LampStatusLabel.Text = isOn ? "Включена" : "Выключена";
        LampStatusLabel.TextColor = isOn ? Color.FromArgb("#E6BD69") : Color.FromArgb("#A9B9AA");
        LampButton.Text = isOn ? "Выключить фитоленту" : "Включить фитоленту";
        LampButton.BackgroundColor = isOn ? Color.FromArgb("#A04444") : Color.FromArgb("#347A46");
    }

    private void OnSimulatorModeClicked(object? sender, EventArgs e)
    {
        _serverMode = false;
        ResetControlsToDefault();
        ServerSettingsLayout.IsVisible = false;
        SimulatorModeButton.BackgroundColor = Color.FromArgb("#347A46");
        SimulatorModeButton.TextColor = Colors.White;
        ServerModeButton.BackgroundColor = Color.FromArgb("#26352A");
        ServerModeButton.TextColor = Color.FromArgb("#B9C8BA");
        UpdateInterface(_simulator.ToSensorData());
    }

    private async void OnServerModeClicked(object? sender, EventArgs e)
    {
        _serverMode = true;
        ResetControlsToDefault();
        ServerSettingsLayout.IsVisible = true;
        SimulatorModeButton.BackgroundColor = Color.FromArgb("#26352A");
        SimulatorModeButton.TextColor = Color.FromArgb("#B9C8BA");
        ServerModeButton.BackgroundColor = Color.FromArgb("#347A46");
        ServerModeButton.TextColor = Colors.White;
        SetConnectionStatus(false, "Подключение не выполнено");
        LastUpdateLabel.Text = "Укажи адрес сервера и нажми «Подключиться»";

        // При входе в режим сервера отправляем безопасные исходные команды.
        try
        {
            await _apiClient.SetPumpAsync(_serverUrl, false);
            await _apiClient.SetLampAsync(_serverUrl, false, 100);
        }
        catch (Exception ex)
        {
            SetConnectionStatus(false, $"Не удалось сбросить устройства: {ex.Message}");
        }
    }

    private void ResetControlsToDefault()
    {
        _simulator.IsPumpOn = false;
        _simulator.IsLampOn = false;
        _simulator.LampBrightness = 100;

        _updatingBrightnessFromState = true;
        BrightnessSlider.Value = 100;
        BrightnessLabel.Text = "100 %";
        _updatingBrightnessFromState = false;

        SetPumpVisual(false);
        SetLampVisual(false);
    }

    private async void OnConnectClicked(object? sender, EventArgs e)
    {
        var enteredUrl = ServerUrlEntry.Text?.Trim().TrimEnd('/');
        if (!Uri.TryCreate(enteredUrl, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            await DisplayAlert("Некорректный адрес", "Введи адрес в формате http://192.168.x.x:5000", "OK");
            return;
        }

        _serverUrl = uri.ToString().TrimEnd('/');
        Preferences.Default.Set("server_url", _serverUrl);
        await RefreshAsync();
    }

    private async void OnPumpClicked(object? sender, EventArgs e)
    {
        var turnOn = PumpButton.Text == "Включить полив";
        try
        {
            if (_serverMode)
            {
                await _apiClient.SetPumpAsync(_serverUrl, turnOn);
                await RefreshAsync();
            }
            else
            {
                _simulator.IsPumpOn = turnOn;
                UpdateInterface(_simulator.ToSensorData());
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка управления насосом", ex.Message, "OK");
        }
    }

    private async void OnLampClicked(object? sender, EventArgs e)
    {
        var turnOn = LampButton.Text == "Включить фитоленту";
        try
        {
            if (_serverMode)
            {
                await _apiClient.SetLampAsync(_serverUrl, turnOn, (int)BrightnessSlider.Value);
                await RefreshAsync();
            }
            else
            {
                _simulator.IsLampOn = turnOn;
                UpdateInterface(_simulator.ToSensorData());
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка управления фитолентой", ex.Message, "OK");
        }
    }

    private void OnBrightnessChanged(object? sender, ValueChangedEventArgs e)
    {
        var brightness = (int)Math.Round(e.NewValue);
        BrightnessLabel.Text = $"{brightness} %";
        if (!_serverMode && !_updatingBrightnessFromState)
            _simulator.LampBrightness = brightness;
    }

    private async void OnBrightnessDragCompleted(object? sender, EventArgs e)
    {
        if (!_serverMode)
            return;

        try
        {
            await _apiClient.SetBrightnessAsync(_serverUrl, (int)Math.Round(BrightnessSlider.Value));
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка изменения яркости", ex.Message, "OK");
        }
    }
}
