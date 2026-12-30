using MiniSafeEats.Models;
using MiniSafeEats.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MiniSafeEats.ViewModels
{
    public class ProfileViewModels : baseViewModels
    {
        private readonly IDataBaseServices _dbService;
        private int _currentUserId;

        private string _username = string.Empty;
        // שם המשתמשת המחוברת
        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged();
            }
        }

        private string _email = string.Empty;
        // כתובת האימייל של המשתמשת המחוברת
        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged();
            }
        }

        private bool _isLoading;
        // מציין האם מתבצעת טעינה או שמירה מול מסד הנתונים
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsNotLoading));
            }
        }

        public bool IsNotLoading => !IsLoading;

        // רשימת כל האלרגנים הניתנים לסימון או ביטול סימון במסך הפרופיל
        public ObservableCollection<SelectAllergenViewModels> Allergens { get; } = new();

        public ICommand SaveAllergensCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand LoadProfileCommand { get; }

        public ProfileViewModels(IDataBaseServices dbService)
        {
            _dbService = dbService;
            SaveAllergensCommand = new Command(async () => await SaveAllergensAsync());
            LogoutCommand = new Command(async () => await LogoutAsync());
            LoadProfileCommand = new Command(async () => await LoadProfileAsync());
        }

        // טעינת פרטי המשתמשת והאלרגנים שלה מהמסד
        public async Task LoadProfileAsync()
        {
            try
            {
                IsLoading = true;
                _currentUserId = Preferences.Get("CurrentUserId", 0);

                if (_currentUserId <= 0)
                    return;

                // שליפת פרטי המשתמשת
                var user = await _dbService.GetUserByIdAsync(_currentUserId);
                if (user != null)
                {
                    Username = user.Username ?? string.Empty;
                    Email = user.Email ?? string.Empty;
                }

                // שליפת כל האלרגנים במערכת והאלרגנים שכבר מסומנים למשתמשת
                var allAllergens = await _dbService.GetAllergensAsync();
                var userAllergens = await _dbService.GetAllergensForUserAsync(_currentUserId);
                var selectedIds = userAllergens.Select(a => a.AllergenId).ToHashSet();

                Allergens.Clear();
                foreach (var allergen in allAllergens)
                {
                    Allergens.Add(new SelectAllergenViewModels
                    {
                        AllergenId = allergen.AllergenId,
                        Name = allergen.Name,
                        IsSelected = selectedIds.Contains(allergen.AllergenId)
                    });
                }
            }
            catch (Exception ex)
            {
                if (Shell.Current != null)
                {
                    await Shell.Current.DisplayAlertAsync("שגיאה", $"לא ניתן לטעון את פרטי המשתמשת: {ex.Message}", "אישור");
                }
            }
            finally
            {
                IsLoading = false;
            }
        }

        // שמירת שינויים באלרגנים של המשתמשת
        private async Task SaveAllergensAsync()
        {
            if (IsLoading || _currentUserId <= 0)
                return;

            try
            {
                IsLoading = true;

                // שליפת הרשימה הקודמת כדי להשוות מה הוסף ומה הוסר
                var existingAllergens = await _dbService.GetAllergensForUserAsync(_currentUserId);
                var existingIds = existingAllergens.Select(a => a.AllergenId).ToHashSet();

                foreach (var item in Allergens)
                {
                    if (item.IsSelected && !existingIds.Contains(item.AllergenId))
                    {
                        await _dbService.AddUserAllergenAsync(_currentUserId, item.AllergenId);
                    }
                    else if (!item.IsSelected && existingIds.Contains(item.AllergenId))
                    {
                        await _dbService.RemoveUserAllergenAsync(_currentUserId, item.AllergenId);
                    }
                }

                if (Shell.Current != null)
                {
                    await Shell.Current.DisplayAlertAsync("הצלחה", "האלרגנים שלך עודכנו בהצלחה!", "אישור");
                }
            }
            catch (Exception ex)
            {
                if (Shell.Current != null)
                {
                    await Shell.Current.DisplayAlertAsync("שגיאה", $"לא ניתן לשמור את השינויים: {ex.Message}", "אישור");
                }
            }
            finally
            {
                IsLoading = false;
            }
        }

        // התנתקות מהמערכת ומעבר חזרה למסך ההתחברות
        private async Task LogoutAsync()
        {
            Preferences.Remove("CurrentUserId");

            if (Shell.Current != null)
            {
                await Shell.Current.GoToAsync("//LoginPage");
            }
        }
    }
}