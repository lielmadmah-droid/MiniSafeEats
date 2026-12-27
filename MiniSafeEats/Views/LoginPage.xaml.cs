using MiniSafeEats.ViewModels;

namespace MiniSafeEats.Views
{
    public partial class LoginPage : ContentPage
    {
        // קונסטרקטור שמקבל את מודל התצוגה באופן אוטומטי מהזרקת התלויות
        public LoginPage(LoginViewModels viewModel)
        {
            // טוען את כל הרכיבים הוויזואליים שהגדרנו בקובץ העיצוב
            InitializeComponent();

            // מקשר את מודל התצוגה לדף כדי שכל קישורי הנתונים יעבדו
            BindingContext = viewModel;
        }
    }
}
