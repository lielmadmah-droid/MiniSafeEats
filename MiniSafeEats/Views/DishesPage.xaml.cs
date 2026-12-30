using MiniSafeEats.ViewModels;

namespace MiniSafeEats.Views;

public partial class DishesPage : ContentPage
{
    // קבלת מודל התצוגה באמצעות הזרקת תלויות והגדרתו כהקשר הנתונים של העמוד
    public DishesPage(DishesViewModels viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}