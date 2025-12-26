using FitRockApp.Services;

namespace FitRockApp.Pages;

public partial class HistoryPage : ContentPage
{
    private readonly AppDb _db;

    public HistoryPage(AppDb db)
    {
        InitializeComponent();
        _db = db;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    private async void OnRefresh(object sender, EventArgs e)
    {
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        List.ItemsSource = await _db.GetActivitiesAsync();
    }
}
