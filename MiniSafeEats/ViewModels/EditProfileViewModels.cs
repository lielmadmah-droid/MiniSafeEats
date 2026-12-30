using MiniSafeEats.Models;
using MiniSafeEats.Services;
using System;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MiniSafeEats.ViewModels
{
    public class EditProfileViewModels : baseViewModels
    {
        // שירות הגישה למסד הנתונים (מוזרק דרך הבנאי)
        private readonly IDataBaseServices _dbService;
        // אובייקט המשתמשת המחוברת שנשלף מהמסד
        private User? _currentUser;

        // שדה להזנת כתובת אימייל חדשה בתיבת הקלט
        private string _newEmail = string.Empty;
        public string NewEmail
        {
            get => _newEmail;
            set
            {
                _newEmail = value;
                OnPropertyChanged(); // מעדכן את התצוגה ב-XAML
            }
        }

        // שדה להזנת הסיסמה הנוכחית לצורך אימות לפני החלפת סיסמה
        private string _currentPassword = string.Empty;
        public string CurrentPassword
        {
            get => _currentPassword;
            set
            {
                _currentPassword = value;
                OnPropertyChanged();
            }
        }

        // שדה להזנת הסיסמה החדשה
        private string _newPassword = string.Empty;
        public string NewPassword
        {
            get => _newPassword;
            set
            {
                _newPassword = value;
                OnPropertyChanged();
            }
        }

        // שדה לאימות הסיסמה החדשה (בדיקה שהוקלדה ללא טעויות)
        private string _confirmNewPassword = string.Empty;
        public string ConfirmNewPassword
        {
            get => _confirmNewPassword;
            set
            {
                _confirmNewPassword = value;
                OnPropertyChanged();
            }
        }

        // מציין האם מתבצעת כרגע פעולה אסינכרונית מול מסד הנתונים
        private bool _isLoading;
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

        // מחזיר אמת כשאין טעינה (מאפשר לחיצה על כפתורים)
        public bool IsNotLoading => !IsLoading;

        // פקודות המחוברות לכפתורים ב-XAML
        public ICommand UpdateEmailCommand { get; }
        public ICommand UpdatePasswordCommand { get; }

        public EditProfileViewModels(IDataBaseServices dbService)
        {
            _dbService = dbService;
            // קישור כל פקודה לפעולה האסינכרונית המתאימה לה
            UpdateEmailCommand = new Command(async () => await UpdateEmailAsync());
            UpdatePasswordCommand = new Command(async () => await UpdatePasswordAsync());
        }

        // טעינת פרטי המשתמשת הנוכחית כדי למלא מראש את שדה האימייל
        public async Task LoadUserAsync()
        {
            try
            {
                IsLoading = true;
                // שליפת מזהה המשתמשת מהזיכרון המקומי של המכשיר
                int currentUserId = Preferences.Get("CurrentUserId", 0);

                if (currentUserId <= 0)
                    return;

                // שליפת המשתמשת מהמסד ושמירתה במשתנה המחלקה
                _currentUser = await _dbService.GetUserByIdAsync(currentUserId);
                if (_currentUser != null)
                {
                    NewEmail = _currentUser.Email ?? string.Empty;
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

        // עדכון כתובת אימייל עם בדיקות תקינות (ולידציה)
        private async Task UpdateEmailAsync()
        {
            // מניעת לחיצות כפולות בזמן טעינה או כשאין משתמשת טעונה
            if (IsLoading || _currentUser == null)
                return;

            // הסרת רווחים מיותרים מההתחלה ומהסוף של האימייל שהוקלד
            var cleanEmail = NewEmail?.Trim() ?? string.Empty;

            // בדיקה בסיסית שהאימייל לא ריק ומכיל שטרודל ונקודה
            if (string.IsNullOrWhiteSpace(cleanEmail) || !cleanEmail.Contains("@") || !cleanEmail.Contains("."))
            {
                if (Shell.Current != null)
                    await Shell.Current.DisplayAlertAsync("שגיאה", "נא להזין כתובת אימייל תקינה.", "אישור");
                return;
            }

            // בדיקה שהאימייל החדש שונה מהאימייל שכבר שמור (ללא תלות באותיות גדולות/קטנות)
            if (cleanEmail.Equals(_currentUser.Email, StringComparison.OrdinalIgnoreCase))
            {
                if (Shell.Current != null)
                    await Shell.Current.DisplayAlertAsync("שים לב", "כתובת האימייל שהוזנה זהה לכתובת הנוכחית.", "אישור");
                return;
            }

            try
            {
                IsLoading = true;

                // בדיקה במסד האם האימייל כבר תפוס על ידי משתמשת אחרת
                var existingUser = await _dbService.GetUserByEmailAsync(cleanEmail);
                if (existingUser != null && existingUser.UserId != _currentUser.UserId)
                {
                    if (Shell.Current != null)
                        await Shell.Current.DisplayAlertAsync("שגיאה", "כתובת האימייל כבר קיימת במערכת.", "אישור");
                    return;
                }

                // עדכון האימייל באובייקט המשתמשת ושמירתו במסד הנתונים
                _currentUser.Email = cleanEmail;
                await _dbService.SaveUserAsync(_currentUser);

                if (Shell.Current != null)
                    await Shell.Current.DisplayAlertAsync("הצלחה", "כתובת האימייל עודכנה בהצלחה!", "אישור");
            }
            catch (Exception ex)
            {
                if (Shell.Current != null)
                    await Shell.Current.DisplayAlertAsync("שגיאה", $"אירעה שגיאה בעדכון האימייל: {ex.Message}", "אישור");
            }
            finally
            {
                IsLoading = false;
            }
        }

        // עדכון סיסמה עם בדיקת סיסמה נוכחית ואימות התאמה
        private async Task UpdatePasswordAsync()
        {
            if (IsLoading || _currentUser == null)
                return;

            // בדיקה שאף אחד משדות הסיסמה לא נשאר ריק
            if (string.IsNullOrWhiteSpace(CurrentPassword) ||
                string.IsNullOrWhiteSpace(NewPassword) ||
                string.IsNullOrWhiteSpace(ConfirmNewPassword))
            {
                if (Shell.Current != null)
                    await Shell.Current.DisplayAlertAsync("שגיאה", "יש למלא את כל שדות הסיסמה.", "אישור");
                return;
            }

            // בדיקה שהסיסמה הנוכחית שהוזנה תואמת לסיסמה השמורה במסד
            if (_currentUser.PasswordHash != CurrentPassword)
            {
                if (Shell.Current != null)
                    await Shell.Current.DisplayAlertAsync("שגיאה", "הסיסמה הנוכחית שגויה.", "אישור");
                return;
            }

            // בדיקת אורך מינימלי לסיסמה החדשה
            if (NewPassword.Length < 4)
            {
                if (Shell.Current != null)
                    await Shell.Current.DisplayAlertAsync("שגיאה", "הסיסמה החדשה חייבת להכיל לפחות 4 תווים.", "אישור");
                return;
            }

            // בדיקה שהסיסמה החדשה ושדה האימות זהים
            if (NewPassword != ConfirmNewPassword)
            {
                if (Shell.Current != null)
                    await Shell.Current.DisplayAlertAsync("שגיאה", "הסיסמאות החדשות אינן תואמות.", "אישור");
                return;
            }

            try
            {
                IsLoading = true;

                // שמירת הסיסמה החדשה באובייקט ועדכון מסד הנתונים
                _currentUser.PasswordHash = NewPassword;
                await _dbService.SaveUserAsync(_currentUser);

                // איפוס שדות הסיסמה במסך לאחר הצלחה
                CurrentPassword = string.Empty;
                NewPassword = string.Empty;
                ConfirmNewPassword = string.Empty;

                if (Shell.Current != null)
                    await Shell.Current.DisplayAlertAsync("הצלחה", "הסיסמה עודכנה בהצלחה!", "אישור");
            }
            catch (Exception ex)
            {
                if (Shell.Current != null)
                    await Shell.Current.DisplayAlertAsync("שגיאה", $"אירעה שגיאה בעדכון הסיסמה: {ex.Message}", "אישור");
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}