using MiniSafeEats.ViewModels;

namespace MiniSafeEats.Views;

// מחלקת מסך הבית היורשת ממחלקת עמוד בסיסית
// המילה החלקית מציינת שהמחלקה הזו מחוברת לקובץ העיצוב שלה
public partial class MainPage : ContentPage
{
    // משתנה פרטי לקריאה בלבד שישמור את אובייקט הלוגיקה של המסך לכל אורך חיי העמוד
    private readonly MainViewModels _viewModel;

    // פעולת הבנייה של המסך שמקבלת את אובייקט הלוגיקה באופן אוטומטי מהמערכת
    public MainPage(MainViewModels viewModel)
    {
        // טעינת כל רכיבי העיצוב שהוגדרו בקובץ העיצוב של המסך
        InitializeComponent();

        // שמירת אובייקט הלוגיקה שהתקבל בתוך המשתנה הפרטי של המחלקה
        _viewModel = viewModel;

        // חיבור העיצוב של המסך לנתונים ולפקודות שנמצאים במחלקת הלוגיקה
        BindingContext = _viewModel;
    }

    // פעולה מובנית שרצה באופן אוטומטי בכל פעם שהמסך מופיע על צג המכשיר
    protected override async void OnAppearing()
    {
        // הרצת הפעולה המקורית של מערכת ההפעלה כדי שהמסך ייטען בצורה תקינה
        base.OnAppearing();

        // קריאה אסינכרונית לטעינת רשימת המסעדות ממסד הנתונים והמתנה לסיום הטעינה
        await _viewModel.LoadRestaurantsAsync();
    }
    private async void OnProfileClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ProfilePage));
    }
}