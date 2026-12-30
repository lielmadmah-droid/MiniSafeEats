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
        // שירות הגישה למסד הנתונים מוזרק דרך הבנאי
        private readonly IDataBaseServices _dbService;
        // שמירת מזהה המשתמשת המחוברת לשימוש בכל הפעולות במחלקה
        private int _currentUserId;

        private string _username = string.Empty;
        // שם המשתמשת המחוברת שמוצג בראש המסך
        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged(); // מודיע למסך לרענן את התצוגה של השם
            }
        }

        private string _email = string.Empty;
        // כתובת האימייל הנוכחית של המשתמשת המחוברת
        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged(); // מודיע למסך לרענן את תצוגת האימייל
            }
        }

        private bool _isLoading;
        // מציין האם מתבצעת כרגע טעינה או שמירה מול מסד הנתונים
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
                // מעדכן גם את המאפיין ההפוך כדי לנעול או לשחרר כפתורים במסך
                OnPropertyChanged(nameof(IsNotLoading));
            }
        }

        // מאפיין הפוך להאם נטען מחזיר אמת כשאין טעינה מאפשר לחיצה על כפתורים
        public bool IsNotLoading => !IsLoading;

        // אוסף האלרגנים שנטען למסך אובזרוובול קולקשן מעדכנת את הממשק אוטומטית בכל הוספה או מחיקה
        public ObservableCollection<SelectAllergenViewModels> Allergens { get; } = new();

        // פקודות המחוברות לכפתורים בקזאמל כדי לבצע פעולות אסינכרוניות מול מסד הנתונים
        public ICommand SaveAllergensCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand LoadProfileCommand { get; }

        public ProfileViewModels(IDataBaseServices dbService)
        {
            _dbService = dbService;
            // קישור כל פקודה לפעולה האסינכרונית המתאימה לה
            SaveAllergensCommand = new Command(async () => await SaveAllergensAsync());
            LogoutCommand = new Command(async () => await LogoutAsync());
            LoadProfileCommand = new Command(async () => await LoadProfileAsync());
        }

        // טעינת פרטי המשתמשת והאלרגנים שלה ממסד הנתונים
        public async Task LoadProfileAsync()
        {
            try
            {
                // הפעלת מצב טעינה מציג ספינר ונועל כפתורים
                IsLoading = true;
                // שליפת מזהה המשתמשת מהזיכרון המקומי של המכשיר ברירת מחדל 0 אם לא נמצא
                _currentUserId = Preferences.Get("CurrentUserId", 0);

                // אם אין משתמשת מחוברת (מזהה לא תקין), יוצאים מהפעולה
                if (_currentUserId <= 0)
                    return;

                // שליפת פרטי המשתמשת מהמסד והצבתם במאפיינים המחוברים למסך
                var user = await _dbService.GetUserByIdAsync(_currentUserId);
                if (user != null)
                {
                    Username = user.Username ?? string.Empty;
                    Email = user.Email ?? string.Empty;
                }

                // שליפת כל האלרגנים הקיימים במערכת
                var allAllergens = await _dbService.GetAllergensAsync();
                // שליפת רק האלרגנים שכבר מסומנים עבור המשתמשת הזו
                var userAllergens = await _dbService.GetAllergensForUserAsync(_currentUserId);
                // הפיכת המזהים להזסאט כדי שהחיפוש בהם קונטיינס יהיה מהיר ויעיל
                var selectedIds = userAllergens.Select(a => a.AllergenId).ToHashSet();

                // ניקוי הרשימה הקודמת לפני שממלאים מחדש כדי שלא יהיו כפילויות
                Allergens.Clear();
                foreach (var allergen in allAllergens)
                {
                    // הוספת כל אלרגן לרשימה עם סימון האם הוא כבר שמור אצל המשתמשת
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
                // תפיסת שגיאות בלתי צפויות והצגת הודעה דרך מעטפת האפליקציה
                if (Shell.Current != null)
                {
                    await Shell.Current.DisplayAlertAsync("שגיאה", $"לא ניתן לטעון את פרטי המשתמשת: {ex.Message}", "אישור");
                }
            }
            finally
            {
                // שחרור מצב הטעינה תמיד גם אם הצליח וגם אם הייתה שגיאה
                IsLoading = false;
            }
        }

        // שמירת השינויים שבוצעו ברשימת האלרגנים של המשתמשת
        private async Task SaveAllergensAsync()
        {
            if (IsLoading || _currentUserId <= 0)
                return;

            try
            {
                IsLoading = true;

                // שליפת האלרגנים ששמורים כרגע במסד כדי להשוות למה שמסומן במסך
                var existingAllergens = await _dbService.GetAllergensForUserAsync(_currentUserId);
                var existingIds = existingAllergens.Select(a => a.AllergenId).ToHashSet();

                foreach (var item in Allergens)
                {
                    // אם האלרגן סומן במסך ולא היה קיים במסד מוסיפים אותו לטבלת הקישור
                    if (item.IsSelected && !existingIds.Contains(item.AllergenId))
                    {
                        await _dbService.AddUserAllergenAsync(_currentUserId, item.AllergenId);
                    }
                    // אם הוסר הסימון במסך והוא כן היה קיים במסד מוחקים אותו מטבלת הקישור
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
            // מחיקת מזהה המשתמשת מהזיכרון המקומי כדי שהמערכת תדע שאין משתמשת מחוברת
            Preferences.Remove("CurrentUserId");

            // ניווט מוחלט (//) למסך ההתחברות דרך מעטפת האפליקציה, שמנקה את היסטוריית הניווט הקודמת
            if (Shell.Current != null)
            {
                await Shell.Current.GoToAsync("//LoginPage");
            }
        }
    }
}