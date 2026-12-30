using MiniSafeEats.ViewModels;

namespace MiniSafeEats.Views;

public partial class EditProfilePage : ContentPage
{
    private readonly EditProfileViewModels _viewModel;

    public EditProfilePage(EditProfileViewModels viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // טעינת פרטי המשתמשת הנוכחית בכל כניסה למסך
        await _viewModel.LoadUserAsync();
    }

    // חזרה למסך הפרופיל בלחיצה על החץ
    private async void OnBackClicked(object sender, EventArgs e)
    {
        try
        {
            if (Navigation.NavigationStack.Count > 1)
            {
                await Navigation.PopAsync();
            }
            else if (Shell.Current != null)
            {
                await Shell.Current.GoToAsync("..");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("שגיאה בחזרה", ex.Message, "אישור");
        }
    }

}