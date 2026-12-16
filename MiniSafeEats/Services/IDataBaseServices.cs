using MiniSafeEats.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSafeEats.Services
{
    public interface IDataBaseServices
    {
        // אתחול, נתוני דוגמא ואיפוס


        // ממלא את מסד הנתונים בנתונים ראשוניים (אלרגנים, מסעדה ומנות לדוגמה) אם המסד ריק
        Task SeedSampleDataAsync();

        // מוחק את כל הנתונים מכל הטבלאות בסדר הנכון (קודם טבלאות קישור ואז טבלאות ראשיות) כדי למנוע שגיאות מפתח זר
        Task ClearAllDataAsync();


        //  ניהול משתמשים יוזר עבור התחברות, הרשמה ופרטי משתמש


        // (שולף משתמש לפי מזהה ייחודי. אם קיים אלרגיות, יוטען איתו גם את רשימת האלרגיות שלו (קשר רבים-לרבים)
        Task<User?> GetUserByIdAsync(int userId, bool includeAllergens = false);

        //מחפש ושולף משתמש לפי כתובת אימייל. משמש לאימות פרטים במסך ההתחברות לוג אין וויו
        Task<User?> GetUserByEmailAsync(string email);

        //פעולת עדכון/הוספה. אם יוזר איידי שווה לאפס אז יוצר חדש ואם לא אז מחזיר את המשתמש הקיים. משמש למסך פרופיל משתמש או למסך הרשמה 
        Task<int> SaveUserAsync(User user);

        //מוחק משתמש ממסד הנתונים (ומנקה קודם את הקישורים שלו בטבלת יוזר אלרגן כדי למנוע שגיאות
        Task<int> DeleteUserAsync(User user);

      
        //  ניהול אלרגנים- הרשימה הסגורה במערכת
  

        //מחזיר את רשימת כל האלרגנים הקיימים במערכת. להצגה בשאלון ההרשמה ובמסך הסינון במפה
        Task<List<Allergen>> GetAllergensAsync();

        //מוסיף אלרגן חדש לרשימה הקבועה או מעדכן אלרגן קיים
        Task<int> SaveAllergenAsync(Allergen allergen);

       
        // קשרי גומלין: אלרגנים של משתמשת (טבלת קישור יוזר אלרגן
        

        //מחזיר את רשימת האלרגנים הספציפיים שהמשתמשת סימנה בפרופיל שלה
        Task<List<Allergen>> GetAllergensForUserAsync(int userId);

        //מקשר אלרגן למשתמשת (מוסיף שורה לטבלה המקשרת יוזר אלרגן). משמש במסך פרופיל או הרשמה כדי לשמור את האלרגנים שהמשתמשת סימנה
        Task<int> AddUserAllergenAsync(int userId, int allergenId);

        //מסיר אלרגן מהפרופיל של המשתמשת ומוחק את השורה מהטבלה המקשרת יוזר אלרגן
        Task<int> RemoveUserAllergenAsync(int userId, int allergenId);

       
        //ניהול מסעדות- עבור מפה ראשית וויו והוספת מסעדה וויו
        

        //מחזיר רשימת מסעדות 
        Task<List<Restaurant>> GetRestaurantsAsync(int skip = 0, int take = 20);

        //מחזיר את המספר הכולל של המסעדות הרשומות במסד הנתונים
        Task<int> GetRestaurantsCountAsync();

        //שולף מסעדה לפי שם, כדי לבדוק אם מסעדה כבר קיימת לפני שמירה במסך הוספת מסעדה
        Task<Restaurant?> GetRestaurantByNameAsync(string name);

        //שולף מסעדה לפי מזהה
        Task<Restaurant?> GetRestaurantByIdAsync(int restaurantId, bool includeDishes = false);

        //שומר מסעדה חדשה או מעדכן פרטי מסעדה קיימת אם איידי שווה 0
        Task<int> SaveRestaurantAsync(Restaurant restaurant);

        //מוחק מסעדה מהמסד. כולל מחיקת כל המנות המשויכות אליה
        Task<int> DeleteRestaurantAsync(Restaurant restaurant);


        //ניהול מנות- עבור תפריט מסעדה וויו ופרטי מנה וויו 


        //מחזיר את כל המנות של מסעדה מסוימת אם קיימת אלרגיה טוען גם את האלרגנים של כל מנה
        Task<List<Dish>> GetDishesByRestaurantAsync(int restaurantId, bool includeAllergens = false);

        //שולף מנה בודדת לפי מזהה (כולל רשימת האלרגנים שלה להצגה במסך פרטי מנה פרטי מנה וויו
        Task<Dish?> GetDishByIdAsync(int dishId, bool includeAllergens = true);

        //שומר מנה חדשה למשל אחרי אישור נתוני הצאט או מעדכן מנה קיימת אם איידי שווה 0. משמש במסך פרטי מנה וויו או במסך אישור נתוני צאט
        Task<int> SaveDishAsync(Dish dish);

        //מוחק מנה מהתפריט ומנקה את האלרגנים המקושרים אליה בטבלת מנה ואלרגן
        Task<int> DeleteDishAsync(Dish dish);

        
        // קשרי גומלין: אלרגנים במנה, טבלת קישור מנה אלרגן
        

        //מחזיר את רשימת האלרגנים שמכילה מנה מסוימת
        Task<List<Allergen>> GetAllergensForDishAsync(int dishId);

        //משייך אלרגן למנה מסוימת מוסיף שורה לטבלה המקשרת מנה אלרגן
        Task<int> AddDishAllergenAsync(int dishId, int allergenId);

        //מסיר שיוך של אלרגן ממנה מסוימת
        Task<int> RemoveDishAllergenAsync(int dishId, int allergenId);


        //  פונקציות סינון מיוחדות. הלוגיקה המרכזית של הפרויקט


        // מחזיר רק את המנות הבטוחות למשתמשת במסעדה ספציפית מצליב בין האלרגנים של המשתמשת (יוזר אלרגן) לאלרגנים של כל מנה (מנה אלרגן) ומסנן החוצה מנות מסוכנות
        Task<List<Dish>> GetSafeDishesForUserAsync(int restaurantId, int userId);

        //מחזיר את כמות המנות הבטוחות למשתמשת במסעדה מסוימת, להצגה על התגית במפה הראשית מפה ראשית וויו
        Task<int> GetSafeDishesCountForRestaurantAsync(int restaurantId, int userId);

        //בודק האם מנה ספציפית בטוחה עבור משתמשת נתונה מחזיר אמת אם אין חפיפה באלרגנים, אחרת שקר משמש במסך פרטי מנה וויו כדי להציג אייקון אזהרה אם המנה מסוכנת למשתמשת
        Task<bool> IsDishSafeForUserAsync(int dishId, int userId);
    }
}



