using MiniSafeEats.Models;
using MiniSafeEats.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;


namespace MiniSafeEats.ViewModels
{
    //ממשק מובנה שמאפשר למודל התצוגה לקבל את כל הנתונים שהועברו אליו בזמן הניווט (כמו מזהה המסעדה ושם המסעדה) במקום אחד מסודר
    //המערכת מפעילה אוטומטית את הפונקציה שבתוך הממשק מיד כשהניווט מתבצע, כדי שנוכל קודם לעדכן את הכותרת ואז לטעון את המנות בצורה בטוחה
    public class DishesViewModels : baseViewModels, IQueryAttributable
        {
            private readonly IDataBaseServices _dbService;

            private string _restaurantName = "תפריט המסעדה";
            // שם המסעדה שיוצג בכותרת העליונה של המסך
            public string RestaurantName
            {
                get => _restaurantName;
                set
                {
                    _restaurantName = value;
                    OnPropertyChanged();
                }
            }

            private bool _isLoading;
            // מציין האם הנתונים נטענים כרגע ממסד הנתונים
            public bool IsLoading
            {
                get => _isLoading;
                set
                {
                    _isLoading = value;
                    OnPropertyChanged();
                    // מעדכן את הרשימה שתוצג רק כשהטעינה מסתיימת
                    OnPropertyChanged(nameof(IsNotLoading));
                }
            }

            // מאפיין עזר הפוך לטעינה כדי להציג את הרשימה רק כשאין טעינה פעילה
            public bool IsNotLoading => !IsLoading;

            // רשימת המנות המעוצבת שמוצגת על המסך
            public ObservableCollection<DishDisplayItem> Dishes { get; } = new();

            public DishesViewModels(IDataBaseServices dbService)
            {
                _dbService = dbService;
            }

            // פונקציה שנקראת אוטומטית מיד כשמנווטים למסך הזה כדי לקבל את הנתונים מהנתיב
            public async void ApplyQueryAttributes(IDictionary<string, object> query)
            {
                // שליפת שם המסעדה ופענוח התווים המקודדים חזרה לעברית רגילה
                if (query.TryGetValue("RestaurantName", out var nameObj) && nameObj != null)
                {
                    RestaurantName = Uri.UnescapeDataString(nameObj.ToString() ?? "תפריט המסעדה");
                }

                // שליפת מזהה המסעדה והמרתו למספר שלם כדי לטעון את המנות שלה
                if (query.TryGetValue("RestaurantId", out var idObj) && int.TryParse(idObj?.ToString(), out int restaurantId))
                {
                    await LoadDishesAsync(restaurantId);
                }
            }

            // שליפת כל המנות של המסעדה ובדיקת בטיחות לכל מנה מול האלרגנים של המשתמשת המחוברת
            private async Task LoadDishesAsync(int restaurantId)
            {
                try
                {
                    IsLoading = true;
                    Dishes.Clear();

                // שליפת מזהה המשתמשת המחוברת מהזיכרון המקומי שנשמר בעת ההתחברות או ההרשמה
                int loggedInUserId = Preferences.Get("CurrentUserId", 0);

                // שליפת כל המנות השייכות למסעדה הנבחרת
                List<Dish> dishes = await _dbService.GetDishesByRestaurantAsync(restaurantId);

                    // מעבר על כל מנה ברשימה כדי להביא את האלרגנים שלה ולבדוק אם היא בטוחה
                    foreach (var dish in dishes)
                    {
                        // שליפת האלרגנים הקיימים במנה הנוכחית
                        List<Allergen> allergens = await _dbService.GetAllergensForDishAsync(dish.DishId);

                        // ברירת מחדל בטוחה אלא אם יש משתמשת מחוברת והמנה מכילה אלרגן שלה
                        bool isSafe = true;
                        if (loggedInUserId > 0)
                        {
                            // בדיקת בטיחות המנה לפי סדר הערכים קודם מזהה המנה ואז מזהה המשתמשת
                            isSafe = await _dbService.IsDishSafeForUserAsync(dish.DishId, loggedInUserId);
                        }

                        // יצירת טקסט קריא של שמות האלרגנים מופרדים בפסיקים או הודעה שאין אלרגנים
                        string allergensText = allergens != null && allergens.Count > 0
                            ? "אלרגנים: " + string.Join(", ", allergens.Select(a => a.Name))
                            : "ללא אלרגנים רשומים";

                        // הוספת המנה המעוצבת לרשימה שמוצגת על המסך
                        Dishes.Add(new DishDisplayItem
                        {
                            DishId = dish.DishId,
                            Name = dish.Name ?? string.Empty,
                            Description = dish.Description ?? string.Empty,
                            Category = dish.Category ?? string.Empty,
                            PriceText = dish.Price > 0 ? $"₪{dish.Price:0.##}" : string.Empty,
                            AllergensText = allergensText,
                            IsSafe = isSafe
                        });
                    }
                }
                catch (Exception ex)
                {
                    // הצגת הודעת שגיאה במקרה של תקלה בשליפת המנות
                    if (Shell.Current != null)
                    {
                        await Shell.Current.DisplayAlert("שגיאה", $"לא ניתן לטעון את המנות כרגע: {ex.Message}", "אישור");
                    }
                }
                finally
                {
                    // כיבוי סמל הטעינה והצגת הרשימה
                    IsLoading = false;
                }
            }
        }
}