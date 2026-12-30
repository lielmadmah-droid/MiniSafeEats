using MiniSafeEats.ViewModels;


namespace MiniSafeEats.Views;

public partial class RegisterPage : ContentPage
{
	public RegisterPage(RegisterViewModels registerVM)
	{
		InitializeComponent();
        // מקשר את מודל התצוגה לדף כדי שכל קישורי הנתונים יעבדו
        BindingContext = registerVM;
	}

}