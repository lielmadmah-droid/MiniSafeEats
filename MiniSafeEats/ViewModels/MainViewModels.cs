using MiniSafeEats.Models;
using MiniSafeEats.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using MiniSafeEats.Views;
using System.Windows.Input;

namespace MiniSafeEats.ViewModels
{
    public class MainViewModels:baseViewModels
    {
        private readonly IDataBaseServices _dbService;
        private ObservableCollection<Restaurant> _restaurants = new();
        private bool _isBusy;

        // רשימת המסעדות שתוצג על המסך
        public ObservableCollection<Restaurant> Restaurants
        {
            get => _restaurants;
            set
            {
                _restaurants = value;
                OnPropertyChanged();
            }
        }

        // מציין האם מתבצעת טעינה של הרשימה כרגע
        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                _isBusy = value;
                OnPropertyChanged();
            }
        }

        // פקודה לרענון רשימת המסעדות במשיכה כלפי מטה
        public ICommand LoadRestaurantsCommand { get; }

        // פקודה שמופעלת כשלוחצים על מסעדה ברשימה כדי לעבור לתפריט שלה
        public ICommand SelectRestaurantCommand { get; }

        public MainViewModels(IDataBaseServices dbService)
        {
            _dbService = dbService;
            LoadRestaurantsCommand = new Command(async () => await LoadRestaurantsAsync());
            // חיבור פקודת הלחיצה לפונקציה שמנווטת למסך המנות
            SelectRestaurantCommand = new Command<Restaurant>(async (restaurant) => await OnRestaurantSelectedAsync(restaurant));
        }

        // שליפת כל המסעדות ממסד הנתונים ועדכון התצוגה
        // שליפת כל המסעדות ממסד הנתונים ועדכון התצוגה
        public async Task LoadRestaurantsAsync()
        {
            if (IsBusy)
                return;
            try
            {
                IsBusy = true;
                var list = await _dbService.GetRestaurantsAsync();

                // שליפת מזהה המשתמשת המחוברת תואם למפתח שנשמר בעת ההתחברות
                int currentUserId = Preferences.Default.Get("CurrentUserId", 0);

                Restaurants.Clear();
                foreach (var item in list)
                {
                    // שליפת כמות המנות הבטוחות משאילתת האגריגציה הספירה בשירות מסד הנתונים
                    item.SafeDishesCount = await _dbService.GetSafeDishesCountForRestaurantAsync(item.RestaurantId, currentUserId);
                    Restaurants.Add(item);
                }
            }
            catch (Exception)
            {
                // התעלמות משגיאה זמנית בעת טעינת הנתונים
            }
            finally
            {
                IsBusy = false;
            }
        }
        // ניווט למסך המנות עם מזהה המסעדה ושם המסעדה כפרמטרים בנתיב
        private async Task OnRestaurantSelectedAsync(Restaurant? restaurant)
        {
            // בדיקת בטיחות אם לא נבחרה מסעדה תקינה, לא עושים כלום
            if (restaurant == null)
                return;

            // קידוד שם המסעדה כדי שרווחים או תווים מיוחדים בעברית לא ישברו את הנתיב, בצד השני מפענחים חזרה לטקסט רגיל
            // האופרטור ?? בודק אם השם ריק, אם כן מחזיר מחרוזת ריקה כדי למנוע קריסה
            string encodedName = Uri.EscapeDataString(restaurant.Name ?? string.Empty);

            // מעבר למסך המנות והעברת מזהה המסעדה ושם המסעדה כפרמטרים בנתיב
            await Shell.Current.GoToAsync($"{nameof(DishesPage)}?RestaurantId={restaurant.RestaurantId}&RestaurantName={encodedName}");
        }
    }
}


