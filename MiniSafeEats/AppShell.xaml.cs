namespace MiniSafeEats
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(Views.RegisterPage), typeof(Views.RegisterPage));
            // רישום נתיב הניווט למסך הבית
            Routing.RegisterRoute(nameof(Views.MainPage), typeof(Views.MainPage));
        }
    }
}
