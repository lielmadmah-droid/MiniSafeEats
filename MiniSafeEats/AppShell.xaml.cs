using MiniSafeEats.Views;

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
            // רישום הנתיב למסך המנות כדי לאפשר ניווט אליו ממסך הבית
            Routing.RegisterRoute(nameof(DishesPage), typeof(DishesPage));
            // רישום הנתיב למסך הפרופיל כדי לאפשר מעבר אליו ממסך הבית
            Routing.RegisterRoute(nameof(ProfilePage), typeof(ProfilePage));
        }
    }
}
