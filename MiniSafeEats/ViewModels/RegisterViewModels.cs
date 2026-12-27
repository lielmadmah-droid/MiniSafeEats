using MiniSafeEats.Models;
using MiniSafeEats.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using System.Collections.ObjectModel;

namespace MiniSafeEats.ViewModels
{
    public class RegisterViewModels:baseViewModels
    {
        // רשימת האלרגנים שנטענת ממסד הנתונים להצגה בטופס
        public ObservableCollection<SelectAllergenViewModels> Allergens { get; } = new();
        // שירות הגישה למסד הנתונים
        private readonly IDataBaseServices _dbService;

        // שדות פרטיים לנתוני הטופס
        private string _username = string.Empty;
        private string _email = string.Empty;
        private string _password = string.Empty;
        private string _confirmPassword = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isBusy;

        // מאפיין שם משתמשת
        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged();
            }
        }

        // מאפיין כתובת אימייל
        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged();
            }
        }

        // מאפיין סיסמה
        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
            }
        }

        // מאפיין אימות סיסמה
        public string ConfirmPassword
        {
            get => _confirmPassword;
            set
            {
                _confirmPassword = value;
                OnPropertyChanged();
            }
        }

        // מאפיין להצגת הודעת שגיאה
        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasError));
            }
        }

        // מציין האם קיימת הודעת שגיאה להצגה
        public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

        // מאפיין מצב טעינה
        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                _isBusy = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsNotBusy));
            }
        }

        // מאפיין משלים להפעלת כפתור השליחה כשאין טעינה
        public bool IsNotBusy => !IsBusy;

        // פקודת ביצוע הרשמה
        public ICommand RegisterCommand { get; }

        // פקודת חזרה למסך ההתחברות
        public ICommand GoToLoginCommand { get; }

        // בנאי המקבל את שירות מסד הנתונים דספנדנט איג'קשיין
        public RegisterViewModels(IDataBaseServices dbService)
        {
            _dbService = dbService;
            RegisterCommand = new Command(async () => await OnRegisterAsync());
            GoToLoginCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
            // הפעלת טעינת האלרגנים ברקע ללא המתנה לתוצאה וללא שמירתה במשתנה
            _ = LoadAllergensAsync();
        }

        // טעינת כל האלרגנים ממסד הנתונים והכנסתם לרשימה הניתנת לסימון במסך
        private async Task LoadAllergensAsync()
        {
            var list = await _dbService.GetAllergensAsync();
            Allergens.Clear();
            // מעבר על כל האלרגנים והפיכתם לפריטים שניתן לסמן כבחורים או לא בחורים
            foreach (var allergen in list)
            {
                Allergens.Add(new SelectAllergenViewModels
                {
                    AllergenId = allergen.AllergenId,
                    Name = allergen.Name,
                    IsSelected = false
                });
            }
        }


        // פעולה אסינכרונית לאימות הנתונים ושמירת משתמשת חדשה
        private async Task OnRegisterAsync()
        {
            if (IsBusy)
                return;

            ErrorMessage = string.Empty;

            // בדיקה שכל השדות מלאים
            if (string.IsNullOrWhiteSpace(Username) ||
                string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(Password) ||
                string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                ErrorMessage = "יש למלא את כל השדות";
                return;
            }

            // בדיקה בסיסית לתקינות האימייל
            if (!Email.Contains("@") || !Email.Contains("."))
            {
                ErrorMessage = "כתובת האימייל אינה תקינה";
                return;
            }

            // בדיקת אורך מינימלי לסיסמה
            if (Password.Length < 4)
            {
                ErrorMessage = "הסיסמה חייבת להכיל לפחות 4 תווים";
                return;
            }

            // בדיקת התאמה בין הסיסמה לאימות הסיסמה
            if (Password != ConfirmPassword)
            {
                ErrorMessage = "הסיסמאות אינן תואמות";
                return;
            }

            try
            {
                IsBusy = true;

                // בדיקה האם האימייל כבר קיים במסד הנתונים
                var cleanEmail = Email.Trim();
                var existingUser = await _dbService.GetUserByEmailAsync(cleanEmail);
                if (existingUser != null)
                {
                    ErrorMessage = "כתובת האימייל כבר קיימת במערכת";
                    return;
                }

                // יצירת אובייקט משתמשת חדשה בהתאם למודל
                var newUser = new User
                {
                    Username = Username.Trim(),
                    Email = cleanEmail,
                    PasswordHash = Password,
                    Role = "User"
                };

                // שמירת המשתמשת במסד הנתונים
                await _dbService.SaveUserAsync(newUser);

                // שליפת המשתמשת שנשמרה כדי לקבל את המזהה שלה
                var savedUser = await _dbService.GetUserByEmailAsync(cleanEmail);
                if (savedUser != null)
                {
                    // שמירת האלרגנים שנבחרו בטבלה המקשרת
                    foreach (var item in Allergens.Where(a => a.IsSelected))
                    {
                        await _dbService.AddUserAllergenAsync(savedUser.UserId, item.AllergenId);
                    }

                    Preferences.Set("CurrentUserId", savedUser.UserId);
                    await Shell.Current.GoToAsync("//MainPage");
                }
                else
                {
                    ErrorMessage = "אירעה שגיאה בשמירת המשתמשת";
                }
            }
            catch (Exception)
            {
                ErrorMessage = "אירעה שגיאה בתהליך ההרשמה. נסי שוב";
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
 