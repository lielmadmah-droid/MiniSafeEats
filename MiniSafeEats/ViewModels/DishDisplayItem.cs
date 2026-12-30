using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSafeEats.ViewModels
{
    // מחלקת עזר להצגת מנה ברשימה יחד עם מצב הבטיחות שלה ורשימת האלרגנים
    public class DishDisplayItem
    {
        // מזהה המנה ממסד הנתונים
        public int DishId { get; set; }

        // שם המנה
        public string Name { get; set; } = string.Empty;

        // תיאור קצר של המנה
        public string Description { get; set; } = string.Empty;

        // קטגוריית המנה למשל עיקרית קינוח או שתייה
        public string Category { get; set; } = string.Empty;

        // מחיר מעוצב עם סימן שקלים להצגה נוחה
        public string PriceText { get; set; } = string.Empty;

        // מחרוזת מסודרת של שמות כל האלרגנים הקיימים במנה
        public string AllergensText { get; set; } = string.Empty;

        // האם המנה בטוחה למשתמשת המחוברת אמת או שקר
        public bool IsSafe { get; set; }

        // טקסט התגית שמוצגת על הכרטיסייה
        public string StatusText => IsSafe ? "בטוחה עבורך ✓" : "מכילה אלרגן שלך ⚠";

        // צבע הטקסט והמסגרת של הכרטיסייה ירוק לבטוח אדום למסוכן
        public Color StatusColor => IsSafe ? Color.FromArgb("#2E7D32") : Color.FromArgb("#C62828");

        // צבע רקע עדין לתגית המצב
        public Color StatusBackgroundColor => IsSafe ? Color.FromArgb("#E8F5E9") : Color.FromArgb("#FFEBEE");
    }
}
