using System.Globalization;

namespace MiniSafeEats.Converters
{
    // ממיר קונוורטר שמקבל ערך בוליאני אמת/שקר ומחזיר צבע מתאים לתצוגה בקזאמל
    public class BoolToStatusColorConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            // בדיקה שהערך שהתקבל הוא אכן מסוג בוליאני
            if (value is bool isSafe)
            {
                // אם בטוח לאכילה אמת מחזיר ירוק כהה, אחרת שקר מחזיר אדום
                return isSafe ? Color.FromArgb("#2E7D32") : Color.FromArgb("#C62828");
            }
            // צבע ברירת מחדל אם הערך אינו בוליאני
            return Colors.Gray;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            // לא נדרשת המרה הפוכה מצבע לבוליאני
            throw new NotImplementedException();
        }
    }
}