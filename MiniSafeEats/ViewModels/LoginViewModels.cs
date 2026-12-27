using MiniSafeEats.Models;
using MiniSafeEats.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace MiniSafeEats.ViewModels
{
    // יורשת ומקבלת אוטומטית את מצב הטעינה, מצב אי הטעינה, הכותרת ואת הפעולה לעדכון המסך
    public class LoginViewModels:baseViewModels
    {
        // שדה פרטי לשמירת הגישה למסד הנתונים (מוזרק מבחוץ באמצעות דפנדנסי אינג'קשן
        private readonly IDataBaseServices _databaseService;

        // שדות פרטיים לשמירת הנתונים שהמשתמשת מקלידה במסך
        private string _email = string.Empty;
        private string _password = string.Empty;
        private string _errorMessage = string.Empty;

        // בנאי מקבל את שירות מסד הנתונים מהמערכת מקובץ ההפעלה הראשי
        public LoginViewModels(IDataBaseServices databaseService)
        {
            _databaseService = databaseService;
            Title = "התחברות";

            // חיבור הפקודות לפעולות שירוצו בלחיצה על הכפתורים במסך
            // משתמשים בפקודה אסינכרונית כדי לא לתקוע את ממשק המשתמש בזמן פנייה למסד הנתונים
            LoginCommand = new Command(async () => await OnLoginClickedAsync());
            GoToRegisterCommand = new Command(async () => await OnGoToRegisterClickedAsync());
        }

        //תכונות המחוברות בקישור נתונים לעיצוב המסך 

        // כתובת האימייל שהמשתמשת מזינה
        public string Email
        {
            get => _email;
            set
            {
                if (_email != value)
                {
                    _email = value;
                    // מודיע למסך שהערך השתנה כדי לשמור על סנכרון מלא
                    OnPropertyChanged();
                }
            }
        }

        // הסיסמה שהמשתמשת מזינה
        public string Password
        {
            get => _password;
            set
            {
                if (_password != value)
                {
                    _password = value;
                    OnPropertyChanged();
                }
            }
        }

        // הודעת השגיאה שתוצג למשתמשת אם ההתחברות נכשלת או חסר מידע
        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                if (_errorMessage != value)
                {
                    _errorMessage = value;
                    OnPropertyChanged();
                    // מעדכן גם את תכונת הבדיקה כדי להציג או להסתיר את תווית השגיאה בהתאם
                    OnPropertyChanged(nameof(HasError));
                }
            }
        }

        // תכונת עזר בוליאנית: מחזירה אמת רק אם יש טקסט בתוך הודעת השגיאה
        // משמשת בעיצוב המסך כדי להציג את תווית השגיאה רק כשיש בה צורך
        public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

        //פקודות לכפתורים
        public ICommand LoginCommand { get; }
        public ICommand GoToRegisterCommand { get; }

        // פעולת ההתחברות בודקת תקינות קלט ואז מאמתת מול מסד הנתונים
        private async Task OnLoginClickedAsync()
        {
            // מונע לחיצות כפולות אם כבר מתבצעת בדיקה מול מסד הנתונים
            if (IsLoading)
                return;

            // מנקה הודעת שגיאה קודמת לפני בדיקה חדשה
            ErrorMessage = string.Empty;

            //בדיקת תקינות קלט בסיסית האם הושארו שדות ריקים
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "יש למלא אימייל וסיסמה.";
                return;
            }

            try
            {
                //מפעיל מצב טעינה, חוסם את הכפתורים ומציג מחוון טעינה במסך
                IsLoading = true;

                //חיפוש המשתמשת במסד הנתונים לפי כתובת האימייל לאחר הסרת רווחים מיותרים בהתחלה ובסוף
                var user = await _databaseService.GetUserByEmailAsync(Email.Trim());

                //בדיקה האם המשתמשת קיימת והאם הסיסמה שהוזנה תואמת לסיסמה השמורה
                if (user == null || user.PasswordHash != Password)
                {
                    ErrorMessage = "אימייל או סיסמה שגויים.";
                    return;
                }

                //אם ההתחברות הצליחה שמירת מזהה המשתמשת בזיכרון האפליקציה
                //כדי שבהמשך נוכל לדעת בכל מסך מי המשתמשת המחוברת ולסנן מנות לפי האלרגנים שלה
                Preferences.Set("CurrentUserId", user.UserId);

                //אם ההתחברות הצליחה ניווט למסך הבא או למסך הבית
                await Shell.Current.GoToAsync("//MainPage");
            }
            catch (Exception)
            {
                //תופס תקלות לא צפויות ומונע קריסה של האפליקציה
                ErrorMessage = "אירעה שגיאה במהלך ההתחברות. נסי שוב";
            }
            finally
            {
                //מתבצע תמיד גם אם הצליח וגם אם נכשל משחרר את מצב הטעינה ומחזיר את הכפתורים לפעולה
                IsLoading = false;
            }
        }

        //מעבר למסך ההרשמה בלחיצה על כפתור ההרשמה
        private async Task OnGoToRegisterClickedAsync()
        {
            if (IsLoading)
                return;

            //ניווט יחסי למסך ההרשמה שנגדיר בהמשך בקובץ מעטפת הניווט
            await Shell.Current.GoToAsync("RegisterPage");
        }
    }
}
