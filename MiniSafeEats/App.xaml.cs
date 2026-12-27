using MiniSafeEats.Services;

namespace MiniSafeEats
{
    public partial class App : Application
    {
        // שדה פרטי לשמירת הגישה לשירות מסד הנתונים
        private readonly IDataBaseServices _databaseService;

        // קונסטרקטור שמקבל את שירות מסד הנתונים באמצעות הזרקת תלויות
        public App(IDataBaseServices databaseService)
        {
            InitializeComponent();

            _databaseService = databaseService;

            // הפעלת אתחול הנתונים לדוגמה ברקע מיד עם עליית האפליקציה
            // כך מסד הנתונים יהיה מוכן עם האלרגנים, המסעדה והמנות לדוגמה
            _ = _databaseService.SeedSampleDataAsync();
        }

        // יצירת החלון הראשי של האפליקציה שמציג את מעטפת הניווט
        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}