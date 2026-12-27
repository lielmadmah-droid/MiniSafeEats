using MiniSafeEats.ViewModels;


namespace MiniSafeEats.Views;

public partial class RegisterPage : ContentPage
{
	public RegisterPage(RegisterViewModels registerVM)
	{
		InitializeComponent();
        BindingContext = registerVM;
	}
}