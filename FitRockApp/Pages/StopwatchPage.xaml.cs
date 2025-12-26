namespace FitRockApp.Pages;

public partial class StopwatchPage : ContentPage
{
    private bool _running;
    private DateTime _start;
    private TimeSpan _elapsed = TimeSpan.Zero;

    public StopwatchPage()
    {
        InitializeComponent();
        UpdateUi();
    }

    private void OnStart(object sender, EventArgs e)
    {
        if (_running) return;

        _running = true;
        _start = DateTime.UtcNow;
        LblStatus.Text = "Çalýþýyor";

        Device.StartTimer(TimeSpan.FromMilliseconds(100), () =>
        {
            if (!_running) return false;

            var now = DateTime.UtcNow;
            var total = _elapsed + (now - _start);

            LblTime.Text = Format(total);
            return true;
        });
    }

    private void OnStop(object sender, EventArgs e)
    {
        if (!_running) return;

        _running = false;
        _elapsed += (DateTime.UtcNow - _start);
        LblStatus.Text = "Durduruldu";
        UpdateUi();
    }

    private void OnReset(object sender, EventArgs e)
    {
        _running = false;
        _elapsed = TimeSpan.Zero;
        LblStatus.Text = "Sýfýrlandý";
        UpdateUi();
    }

    private void UpdateUi()
    {
        LblTime.Text = Format(_elapsed);
    }

    private static string Format(TimeSpan ts)
    {
        // mm:ss.d (ör: 01:23.4)
        return $"{(int)ts.TotalMinutes:00}:{ts.Seconds:00}.{ts.Milliseconds / 100}";
    }
}
