using FitRockApp.Models;

namespace FitRockApp.Pages;

public partial class ExerciseDetailPage : ContentPage
{
    private readonly ExerciseInfo _item;

    public ExerciseDetailPage(ExerciseInfo item)
    {
      

        InitializeComponent();
        _item = item;

        Title = item.Name;

        // 👇 RESİM BURADA SET EDİLİYOR
        Img.Source = item.ImageFile;

        LblDesc.Text = item.Description;
        LblSteps.Text = item.StepsText;
    }
}
