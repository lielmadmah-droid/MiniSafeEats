using MiniSafeEats.ViewModels;

namespace MiniSafeEats.Views;

public partial class ProfilePage : ContentPage
{
    private readonly ProfileViewModels _viewModel;

    public ProfilePage(ProfileViewModels viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // טעינה מחדש של פרטי המשתמשת והאלרגנים בכל פעם שנכנסים למסך הפרופיל
        await _viewModel.LoadProfileAsync();
    }
    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}