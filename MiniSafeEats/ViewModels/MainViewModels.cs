using MiniSafeEats.Models;
using MiniSafeEats.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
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

        public MainViewModels(IDataBaseServices dbService)
        {
            _dbService = dbService;
            LoadRestaurantsCommand = new Command(async () => await LoadRestaurantsAsync());
        }

        // שליפת כל המסעדות ממסד הנתונים ועדכון התצוגה
        public async Task LoadRestaurantsAsync()
        {
            if (IsBusy)
                return;

            try
            {
                IsBusy = true;
                var list = await _dbService.GetRestaurantsAsync();

                Restaurants.Clear();
                foreach (var item in list)
                {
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
    }
}

