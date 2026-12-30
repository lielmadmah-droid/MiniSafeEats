using MiniSafeEats.Views;

namespace MiniSafeEats
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(Views.RegisterPage), typeof(Views.RegisterPage));
            // רישום הנתיב למסך המנות כדי לאפשר ניווט אליו ממסך הבית
            Routing.RegisterRoute(nameof(DishesPage), typeof(DishesPage));
            // רישום הנתיב למסך הפרופיל כדי לאפשר מעבר אליו ממסך הבית
            Routing.RegisterRoute(nameof(ProfilePage), typeof(ProfilePage));
            // רישום הנתיב למסך העדכון של הפרופיל כדי לאפשר מעבר אליו ממסך פרטי משתמשת
            Routing.RegisterRoute(nameof(EditProfilePage), typeof(EditProfilePage));

            
        }
    }
}
