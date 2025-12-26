namespace FitRockApp.Pages;

public partial class BmiCaloriesPage : ContentPage
{
    public BmiCaloriesPage()
    {
        InitializeComponent();

        PckGender.SelectedIndex = 0;
        PckActivity.SelectedIndex = 2; // Orta
    }

    private async void OnCalculate(object sender, EventArgs e)
    {
        if (!double.TryParse(EntHeight.Text?.Replace(',', '.'), System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var heightCm) ||
            !double.TryParse(EntWeight.Text?.Replace(',', '.'), System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var weightKg) ||
            !int.TryParse(EntAge.Text, out var age))
        {
            await DisplayAlert("Hata", "Boy / kilo / yaþ sayý olmalý.", "Tamam");
            return;
        }

        if (heightCm <= 0 || weightKg <= 0 || age <= 0)
        {
            await DisplayAlert("Hata", "Deðerler 0'dan büyük olmalý.", "Tamam");
            return;
        }

        if (PckGender.SelectedIndex < 0 || PckActivity.SelectedIndex < 0)
        {
            await DisplayAlert("Hata", "Cinsiyet ve aktivite seç.", "Tamam");
            return;
        }

        // BMI
        var heightM = heightCm / 100.0;
        var bmi = weightKg / (heightM * heightM);

        LblBmi.Text = $"BMI: {bmi:0.0}";
        LblBmiInfo.Text = $"Durum: {BmiStatus(bmi)}";

        // BMR (Mifflin-St Jeor)
        var isMale = PckGender.SelectedIndex == 0;
        var bmr = isMale
            ? (10 * weightKg) + (6.25 * heightCm) - (5 * age) + 5
            : (10 * weightKg) + (6.25 * heightCm) - (5 * age) - 161;

        // Aktivite çarpaný
        var factor = PckActivity.SelectedIndex switch
        {
            0 => 1.2,
            1 => 1.375,
            2 => 1.55,
            3 => 1.725,
            _ => 1.55
        };

        var tdee = bmr * factor;

        LblCalories.Text = $"Günlük Kalori (TDEE): {tdee:0} kcal";
    }

    private static string BmiStatus(double bmi)
    {
        if (bmi < 18.5) return "Zayýf";
        if (bmi < 25) return "Normal";
        if (bmi < 30) return "Fazla kilolu";
        return "Obez";
    }
}
