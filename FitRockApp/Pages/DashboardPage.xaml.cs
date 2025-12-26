using System.Diagnostics;
using FitRockApp.Graphics;
using FitRockApp.Models;
using FitRockApp.Services;

namespace FitRockApp.Pages;

public partial class DashboardPage : ContentPage
{
    private readonly AppDb _db;

    // ✅ Nullable yaptık (CS8618 uyarıları gitsin)
    private RingDrawable? _dSteps;
    private RingDrawable? _dHr;
    private RingDrawable? _dCal;

    // 🔹 Değerler
    private int steps = 1200;
    private int hr = 90;          // ✅ HR başlangıç 90
    private double cal = 45.5;

    // 🔹 Otomatik simülasyon
    private bool _simulationRunning;
    private IDispatcherTimer? _simTimer;

    // 🔹 HR kuralları için state
    private int _hrPhase = 0;                 // 0: yükseliş (+2), 1: düşüş (-3)
    private int _stepsSinceHr = 0;            // 40 adım sayacı
    private DateTime _lastHrUpdate = DateTime.MinValue;

    public DashboardPage(AppDb db)
    {
        InitializeComponent();
        _db = db;

        SetupMode();              // ✅ (3)
        _ = RefreshFromDbAsync();  // ✅ (2)
    }

    // ✅ (3) Platforma göre mod yaz
    private void SetupMode()
    {
        if (DeviceInfo.Platform != DevicePlatform.Android)
        {
            if (LblMode != null)
                LblMode.Text = "Mod: Simülasyon (Windows - sensör yok)";
            return;
        }

        if (LblMode != null)
            LblMode.Text = "Mod: Simülasyon (Android - sensör bağlanmadı)";
    }

    // ✅ (2) DB’den bugünün toplamını çek → halkalara bas
    private async Task RefreshFromDbAsync()
    {
        try
        {
            var summary = await _db.GetTodaySummaryAsync();

            steps = summary.Steps;
            hr = summary.HeartRateBpmAvg == 0 ? 90 : summary.HeartRateBpmAvg;
            cal = summary.Calories;

            ResetHrState(); // ✅ DB'den gelince state'i sıfırla
            DrawRings();
        }
        catch
        {
            DrawRings();
        }
    }

    private void DrawRings()
    {
        float stepProgress = Math.Min(steps / 10000f, 1f);
        float hrProgress = Math.Min(hr / 180f, 1f);
        float calProgress = Math.Min((float)(cal / 400.0), 1f);

        // ✅ İlk kez oluşturuluyorsa
        if (_dSteps == null)
        {
            _dSteps = new RingDrawable { Title = "Adım", ValueText = steps.ToString(), Progress = 0f };
            _dHr = new RingDrawable { Title = "Kalp", ValueText = hr.ToString(), Progress = 0f };
            _dCal = new RingDrawable { Title = "Kalori", ValueText = cal.ToString("0.0"), Progress = 0f };

            RingSteps.Drawable = _dSteps;
            RingHr.Drawable = _dHr;
            RingCal.Drawable = _dCal;

            RingSteps.Invalidate();
            RingHr.Invalidate();
            RingCal.Invalidate();

            MainThread.BeginInvokeOnMainThread(async () =>
            {
                await Task.Delay(200);

                AnimateRing(_dSteps, RingSteps, stepProgress, 2000);
                AnimateRing(_dHr!, RingHr, hrProgress, 2000);
                AnimateRing(_dCal!, RingCal, calProgress, 2000);
            });

            return;
        }

        // ✅ Sonradan güncellenirse
        _dSteps.ValueText = steps.ToString();
        _dHr!.ValueText = hr.ToString();
        _dCal!.ValueText = cal.ToString("0.0");

        AnimateRing(_dSteps, RingSteps, stepProgress, 900);
        AnimateRing(_dHr, RingHr, hrProgress, 900);
        AnimateRing(_dCal, RingCal, calProgress, 900);
    }

    // ✅ Device.StartTimer yerine Dispatcher timer
    private void AnimateRing(RingDrawable drawable, GraphicsView view, float target, int ms = 900)
    {
        target = Math.Clamp(target, 0f, 1f);

        var sw = Stopwatch.StartNew();
        var start = drawable.Progress;

        // 60 FPS benzeri
        Dispatcher.StartTimer(TimeSpan.FromMilliseconds(16), () =>
        {
            float t = (float)(sw.Elapsed.TotalMilliseconds / ms);
            if (t >= 1f) t = 1f;

            float eased = 1f - (float)Math.Pow(1f - t, 3);
            drawable.Progress = start + (target - start) * eased;

            view.Invalidate();
            return t < 1f;
        });
    }

    // ✅ Kaydet (SQLite)
    private async void OnSave(object sender, EventArgs e)
    {
        await _db.AddActivityAsync(new ActivityRecord
        {
            Type = "Günlük Aktivite",
            Steps = steps,
            HeartRateBpm = hr,
            Calories = cal,
            Note = _simulationRunning ? "Simülasyon (otomatik)" : "Simülasyon (manuel)",
            CreatedAt = DateTime.Now
        });

        await DisplayAlert("OK", "Kayıt eklendi", "Tamam");
    }

    private async void OnGoHistory(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new HistoryPage(_db));
    }

    private async void OnRefreshToday(object sender, EventArgs e)
    {
        await RefreshFromDbAsync();
        await DisplayAlert("OK", "Bugünün verileri yenilendi.", "Tamam");
    }

    private async void OnClearHistory(object sender, EventArgs e)
    {
        bool ok = await DisplayAlert("Emin misin?",
            "SQLite içindeki tüm geçmiş kayıtları silinecek. Devam edilsin mi?",
            "Evet", "Hayır");

        if (!ok) return;

        StopSimulationInternal();
        await _db.ClearAllActivitiesAsync();

        steps = 0;
        hr = 90;
        cal = 0;

        ResetHrState();
        DrawRings();

        if (LblMode != null)
            LblMode.Text = "Mod: Simülasyon (Geçmiş temizlendi)";

        await DisplayAlert("OK", "Tüm geçmiş temizlendi.", "Tamam");
    }

    // ✅ Reset
    private void OnReset(object sender, EventArgs e)
    {
        StopSimulationInternal();

        steps = 0;
        hr = 90;
        cal = 0;

        ResetHrState();
        DrawRings();

        if (LblMode != null)
            LblMode.Text = "Mod: Simülasyon (Sıfırlandı)";
    }

    private void ResetHrState()
    {
        _hrPhase = 0;
        _stepsSinceHr = 0;
        _lastHrUpdate = DateTime.MinValue;
    }

    // =========================
    // ✅ OTOMATİK SİMÜLASYON
    // =========================

    private void OnStartSimulation(object sender, EventArgs e)
    {
        if (_simulationRunning) return;

        _simulationRunning = true;

        _simTimer = Dispatcher.CreateTimer();
        _simTimer.Interval = TimeSpan.FromSeconds(2);

        _simTimer.Tick += (s, args) =>
        {
            // ✅ Adım 10'ar artsın
            steps += 10;

            // ✅ Kalori: 10 adım = 0.4
            cal += 0.4;

            // ✅ HR kuralı
            UpdateHrByRules();

            DrawRings();
        };

        _simTimer.Start();

        if (LblMode != null)
            LblMode.Text = "Mod: Simülasyon (Çalışıyor)";
    }

    private void OnStopSimulation(object sender, EventArgs e)
    {
        StopSimulationInternal();

        if (LblMode != null)
            LblMode.Text = "Mod: Simülasyon (Durdu)";
    }

    private void StopSimulationInternal()
    {
        _simulationRunning = false;

        if (_simTimer != null)
        {
            _simTimer.Stop();
            _simTimer = null;
        }
    }

    // =========================
    // ✅ HR KURALLARI
    // =========================

    private void UpdateHrByRules()
    {
        const int minHr = 90;
        const int maxHr = 115;

        var now = DateTime.UtcNow;

        // YÜKSELİŞ: 3 sn'de bir +2, ama 40 adımda bir
        if (_hrPhase == 0)
        {
            _stepsSinceHr += 10;

            if (_stepsSinceHr < 40)
                return;

            if (_lastHrUpdate != DateTime.MinValue &&
                (now - _lastHrUpdate).TotalSeconds < 3)
                return;

            hr += 2;
            _stepsSinceHr = 0;
            _lastHrUpdate = now;

            if (hr >= maxHr)
            {
                hr = maxHr;
                _hrPhase = 1; // düşüşe geç
                _lastHrUpdate = DateTime.MinValue;
            }

            return;
        }

        // DÜŞÜŞ: 2 sn'de bir -3, 90'a kadar
        if (_hrPhase == 1)
        {
            if (_lastHrUpdate != DateTime.MinValue &&
                (now - _lastHrUpdate).TotalSeconds < 2)
                return;

            hr -= 3;
            _lastHrUpdate = now;

            if (hr <= minHr)
            {
                hr = minHr;
                _hrPhase = 0; // tekrar yükselişe dön
                _stepsSinceHr = 0;
                _lastHrUpdate = DateTime.MinValue;
            }
        }
    }
}
