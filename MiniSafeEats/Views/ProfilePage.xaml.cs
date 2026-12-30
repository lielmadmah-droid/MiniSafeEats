using MiniSafeEats.ViewModels;

namespace MiniSafeEats.Views;

public partial class ProfilePage : ContentPage
{
    // משתנה פרטי ששומר את האובייקט של הוויו מודל כדי שנוכל להפעיל דרכו פונקציות מהקוד
    private readonly ProfileViewModels _viewModel;

    // הבנאי של המסך מקבל את הוויו מודל בהזרקת תלות
    public ProfilePage(ProfileViewModels viewModel)
    {
        InitializeComponent(); // טוען את העיצוב מתוך הקובץ קזאמל ומחבר את הרכיבים למשתנים במחלקה
        _viewModel = viewModel; // שמירת הוויו מודל שהתקבל במשתנה המקומי של המחלקה
        BindingContext = _viewModel; // חיבור הנתונים והפקודות של הקזאמל לוויו מודל הזה
    }

    // מתודה שרצה אוטומטית בכל פעם שהמסך מופיע כולל כשחוזרים אליו ממסך אדיטור
    protected override async void OnAppearing()
    {
        base.OnAppearing(); // הפעלת ההתנהגות הרגילה של קונטנט פייג בזמן הופעת המסך
        await Task.Delay(100); // השהיה קצרה (100 אלפיות שנייה) כדי לאפשר לאנימציית החזרה באנדרואיד להסתיים לפני עדכון הנתונים
        await _viewModel.LoadProfileAsync(); // טעינה מחדש של פרטי המשתמשת והאלרגנים ממסד הנתונים
    }

    // פעולה שמופעלת בלחיצה על כפתור החזור (→)
    private async void OnBackClicked(object sender, EventArgs e)
    {
        // ניווט שלב אחד אחורה בהיסטוריית הניווט חזרה למסך המסעדות
        await Shell.Current.GoToAsync("..");
    }

    // פעולה שמופעלת בלחיצה על הכפתור עדכון אימייל וסיסמה
    private async void OnEditProfileClicked(object sender, EventArgs e)
    {
        // ניווט למסך העדכון הנפרד אדיטור
        await Shell.Current.GoToAsync(nameof(EditProfilePage));
    }
}