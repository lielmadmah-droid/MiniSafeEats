using MiniSafeEats.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSafeEats.Services
{
    public class DataBaseServices:IDataBaseServices
    {
        // אובייקט החיבור למסד הנתונים. מתחיל ריק ונוצר רק בפעם הראשונה שצריך לגשת לנתונים
        private SQLiteAsyncConnection? _database;

        // פעולת עזר פנימית שמוודאת שיש חיבור למסד הנתונים ושכל 6 הטבלאות נוצרו
        private async Task InitAsync()
            {
                // אם החיבור כבר פתוח, לא צריך ליצור אותו שוב - פשוט יוצאים
                if (_database is not null)
                    return;

                // פתיחת החיבור לקובץ מסד הנתונים לפי הנתיב וההרשאות שהגדרנו בקונסטנטס
                _database = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);

                // יצירת הטבלאות- אם הטבלה כבר קיימת, הפקודה מדלגת עליה ולא מוחקת נתונים
                await _database.CreateTableAsync<User>();
                await _database.CreateTableAsync<Allergen>();
                await _database.CreateTableAsync<UserAllergen>();
                await _database.CreateTableAsync<Restaurant>();
                await _database.CreateTableAsync<Dish>();
                await _database.CreateTableAsync<DishAllergen>();
            }

            
            // אתחול, נתוני דוגמא ואיפוס

            public async Task SeedSampleDataAsync()
            {
                await InitAsync();

                // אם כבר יש אלרגנים בטבלה, סימן שכבר הכנסנו נתונים ראשוניים ולכן עוצרים
                if (await _database!.Table<Allergen>().CountAsync() > 0)
                    return;

                // הכנסת רשימת אלרגנים קבועה למערכת
                var allergens = new List<Allergen>
            {
                new() { Name = "גלוטן" },
                new() { Name = "לקטוז" },
                new() { Name = "בוטנים" },
                new() { Name = "סויה" },
                new() { Name = "אגוזים" }
            };
                await _database.InsertAllAsync(allergens);

                // שליפת המזהים שנוצרו כדי לקשר אותם למנות לדוגמה
                var allAllergens = await GetAllergensAsync();
                int glutenId = allAllergens.First(a => a.Name == "גלוטן").AllergenId;
                int lactoseId = allAllergens.First(a => a.Name == "לקטוז").AllergenId;

                // יצירת מסעדה אחת לדוגמה
                var restaurant = new Restaurant
                {
                    Name = "החמוסייה של ליאל ואיילת",
                    Address = "אחוזה 100, רעננה",
                    //Latitude = 32.1848,
                    //Longitude = 34.8713,
                    PhoneNumber = "09-7777777"
                };
                await _database.InsertAsync(restaurant);

                // יצירת שתי מנות לדוגמה במסעדה
                var safeDish = new Dish
                {
                    RestaurantId = restaurant.RestaurantId,
                    Name = "סלט כרוב קלאסי",
                    Description = "ללא גלוטן וללא מוצרי חלב, מתובל בשמן זית, מלח ומיונז",
                    Price = 54,
                    Category = "ראשונות"
                };
                var notSafeDish = new Dish
                {
                    RestaurantId = restaurant.RestaurantId,
                    Name = "פסטה שמנת פטריות",
                    Description = "פסטה טרייה ברוטב שמנת ופרמזן",
                    Price = 68,
                    Category = "עיקריות"
                };
            await _database.InsertAsync(safeDish);
            await _database.InsertAsync(notSafeDish);

            // יצירת מסעדה שנייה לדוגמה
            var restaurant2 = new Restaurant
            {
                Name = "הפיצרייה של נועה",
                Address = "אחוזה 50, רעננה",
                PhoneNumber = "09-8888888"
            };
            await _database.InsertAsync(restaurant2);

            // הוספת שתי מנות למסעדה השנייה
            var r2Dish1 = new Dish
            {
                RestaurantId = restaurant2.RestaurantId,
                Name = "פיצה מרגריטה ללא גלוטן",
                Description = "בצק מיוחד ללא גלוטן, רוטב עגבניות טרי וגבינת מוצרלה",
                Price = 62,
                Category = "עיקריות"
            };
            var r2Dish2 = new Dish
            {
                RestaurantId = restaurant2.RestaurantId,
                Name = "סלט קפרזה",
                Description = "עגבניות שרי, כדורי מוצרלה, בזיליקום ושמן זית",
                Price = 48,
                Category = "ראשונות"
            };
            await _database.InsertAsync(r2Dish1);
            await _database.InsertAsync(r2Dish2);

            // יצירת מסעדה שלישית לדוגמה
            var restaurant3 = new Restaurant
            {
                Name = "בית הקפה הירוק",
                Address = "ויצמן 12, רעננה",
                PhoneNumber = "09-6666666"
            };
            await _database.InsertAsync(restaurant3);

            // הוספת שתי מנות למסעדה השלישית
            var r3Dish1 = new Dish
            {
                RestaurantId = restaurant3.RestaurantId,
                Name = "קערת סמודי טבעונית",
                Description = "בננה, פירות יער, חלב שקדים וגרנולה ללא גלוטן",
                Price = 45,
                Category = "בוקר"
            };
            var r3Dish2 = new Dish
            {
                RestaurantId = restaurant3.RestaurantId,
                Name = "טוסט אבוקדו",
                Description = "לחם כפרי, ממרח אבוקדו טרי, לימון וזרעי שומשום",
                Price = 52,
                Category = "בוקר"
            };
            await _database.InsertAsync(r3Dish1);
            await _database.InsertAsync(r3Dish2);

            // יצירת מסעדה רביעית לדוגמה
            var restaurant4 = new Restaurant
            {
                Name = "המטבח האסייתי",
                Address = "בורוכוב 8, רעננה",
                PhoneNumber = "09-5555555"
            };
            await _database.InsertAsync(restaurant4);

            // הוספת שתי מנות למסעדה הרביעית
            var r4Dish1 = new Dish
            {
                RestaurantId = restaurant4.RestaurantId,
                Name = "מוקפץ ירקות וטופו",
                Description = "אטריות אורז, ברוקולי, גזר, פלפל וטופו ברוטב סויה",
                Price = 58,
                Category = "עיקריות"
            };
            var r4Dish2 = new Dish
            {
                RestaurantId = restaurant4.RestaurantId,
                Name = "סושי אבוקדו ומלפפון",
                Description = "שמונה יחידות רול צמחוני עם אורז סושי ואצת נורי",
                Price = 38,
                Category = "ראשונות"
            };
            await _database.InsertAsync(r4Dish1);
            await _database.InsertAsync(r4Dish2);

            // קישור האלרגנים למנות של המסעדה הראשונה
            await AddDishAllergenAsync(notSafeDish.DishId, glutenId);
            await AddDishAllergenAsync(notSafeDish.DishId, lactoseId);

            // קישור אלרגנים למנות של המסעדה השנייה
            await _database.InsertAsync(new DishAllergen { DishId = r2Dish1.DishId, AllergenId = lactoseId }); // פיצה מרגריטה ללא גלוטן -> לקטוז
            await _database.InsertAsync(new DishAllergen { DishId = r2Dish2.DishId, AllergenId = lactoseId }); // סלט קפרזה -> לקטוז

            // קישור אלרגנים למנות של המסעדה השלישית
            await _database.InsertAsync(new DishAllergen { DishId = r3Dish2.DishId, AllergenId = glutenId });  // טוסט אבוקדו -> גלוטן
                                                                                                               // קערת סמודי טבעונית לל"ג ולל"ל ולכן אין לה קישור

            // קישור אלרגנים למנות של המסעדה הרביעית
            await _database.InsertAsync(new DishAllergen { DishId = r4Dish1.DishId, AllergenId = glutenId });  // מוקפץ (רוטב סויה) -> גלוטן
                                                                                                               // סושי אבוקדו ומלפפון הוא ללא גלוטן וללא לקטוז
                
            }

            public async Task ClearAllDataAsync()
            {
                await InitAsync();

                // מוחקים קודם את הטבלאות המקשרות ורק אחר כך את הטבלאות הראשיות
                await _database!.DeleteAllAsync<DishAllergen>();
                await _database.DeleteAllAsync<UserAllergen>();
                await _database.DeleteAllAsync<Dish>();
                await _database.DeleteAllAsync<Restaurant>();
                await _database.DeleteAllAsync<Allergen>();
                await _database.DeleteAllAsync<User>();
            }


            // ניהול משתמשים
            
        public async Task<User?> GetUserByIdAsync(int userId, bool includeAllergens = false)
            {
                await InitAsync();
                return await _database!.Table<User>().FirstOrDefaultAsync(u => u.UserId == userId);
            }

            public async Task<User?> GetUserByEmailAsync(string email)
            {
                await InitAsync();
                // מחפש משתמשת שהאימייל שלה תואם, למסך התחברות
                return await _database!.Table<User>().FirstOrDefaultAsync(u => u.Email == email);
            }

            public async Task<int> SaveUserAsync(User user)
            {
                await InitAsync();
            // אם המשתמשת כבר קיימת (מזהה שונה מאפס) מעדכנים אותה, אחרת מוסיפים משתמשת חדשה
            if (user.UserId != 0)
                    return await _database!.UpdateAsync(user);
                else
                    return await _database!.InsertAsync(user);
            }

            public async Task<int> DeleteUserAsync(User user)
            {
                await InitAsync();

                // מוחקים קודם את כל הקישורים של המשתמשת בטבלת יוזר אלרגן
                var userAllergens = await _database!.Table<UserAllergen>()
                    .Where(ua => ua.UserId == user.UserId)
                    .ToListAsync();

                foreach (var item in userAllergens)
                    await _database.DeleteAsync(item);

                // מוחקים את המשתמשת עצמה
                return await _database.DeleteAsync(user);
            }


            // ניהול אלרגנים (Allergens)

            public async Task<List<Allergen>> GetAllergensAsync()
            {
                await InitAsync();
                // שולף את כל האלרגנים ממוינים לפי השם
                return await _database!.Table<Allergen>().OrderBy(a => a.Name).ToListAsync();
            }

            public async Task<int> SaveAllergenAsync(Allergen allergen)
            {
                await InitAsync();
                if (allergen.AllergenId != 0)
                    return await _database!.UpdateAsync(allergen);
                else
                    return await _database!.InsertAsync(allergen);
            }


            // קשרי גומלין: אלרגנים של משתמשת

            public async Task<List<Allergen>> GetAllergensForUserAsync(int userId)
            {
                await InitAsync();

                // מוצאים את כל השורות בטבלה המקשרת ששייכות למשתמשת הזו
                var links = await _database!.Table<UserAllergen>()
                    .Where(ua => ua.UserId == userId)
                    .ToListAsync();

                // לוקחים מתוכן רק את מספרי הזיהוי של האלרגנים
                var allergenIds = links.Select(l => l.AllergenId).ToList();

                // שולפים מטבלת האלרגנים את האובייקטים המלאים לפי המזהים
                return await _database.Table<Allergen>()
                    .Where(a => allergenIds.Contains(a.AllergenId))
                    .ToListAsync();
            }

            public async Task<int> AddUserAllergenAsync(int userId, int allergenId)
            {
                await InitAsync();

                // בודקים אם הקישור כבר קיים כדי לא להכניס כפילויות
                var existing = await _database!.Table<UserAllergen>()
                    .FirstOrDefaultAsync(ua => ua.UserId == userId && ua.AllergenId == allergenId);

                if (existing is not null)
                    return 0;

                // מוסיפים שורה חדשה לטבלה המקשרת
                return await _database.InsertAsync(new UserAllergen
                {
                    UserId = userId,
                    AllergenId = allergenId
                });
            }

            public async Task<int> RemoveUserAllergenAsync(int userId, int allergenId)
            {
                await InitAsync();

                var existing = await _database!.Table<UserAllergen>()
                    .FirstOrDefaultAsync(ua => ua.UserId == userId && ua.AllergenId == allergenId);

                if (existing is null)
                    return 0;

                // מוחקים את השורה מהטבלה המקשרת
                return await _database.DeleteAsync(existing);
            }

            
            // ניהול מסעדות 

            public async Task<List<Restaurant>> GetRestaurantsAsync(int skip = 0, int take = 20)
            {
                await InitAsync();
                // שולף מסעדות בחלקים (דפדוף) ממוינות לפי שם
                return await _database!.Table<Restaurant>()
                    .OrderBy(r => r.Name)
                    .Skip(skip)
                    .Take(take)
                    .ToListAsync();
            }

            public async Task<int> GetRestaurantsCountAsync()
            {
                await InitAsync();
                // מחזיר את סך כל המסעדות בטבלה
                return await _database!.Table<Restaurant>().CountAsync();
            }

            public async Task<Restaurant?> GetRestaurantByNameAsync(string name)
            {
                await InitAsync();
                // מחפש מסעדה לפי שם מדויק כדי למנוע כפילויות בהוספת מסעדה חדשה
                return await _database!.Table<Restaurant>().FirstOrDefaultAsync(r => r.Name == name);
            }

            public async Task<Restaurant?> GetRestaurantByIdAsync(int restaurantId, bool includeDishes = false)
            {
                await InitAsync();
                return await _database!.Table<Restaurant>().FirstOrDefaultAsync(r => r.RestaurantId == restaurantId);
            }

            public async Task<int> SaveRestaurantAsync(Restaurant restaurant)
            {
                await InitAsync();
                if (restaurant.RestaurantId != 0)
                    return await _database!.UpdateAsync(restaurant);
                else
                    return await _database!.InsertAsync(restaurant);
            }

            public async Task<int> DeleteRestaurantAsync(Restaurant restaurant)
            {
                await InitAsync();

                //לפני מחיקת המסעדה, מוחקים את כל המנות שלה וגם את האלרגנים של כל מנה
                var dishes = await GetDishesByRestaurantAsync(restaurant.RestaurantId);
                foreach (var dish in dishes)
                    await DeleteDishAsync(dish);

                return await _database!.DeleteAsync(restaurant);
            }


            // ניהול מנות

            public async Task<List<Dish>> GetDishesByRestaurantAsync(int restaurantId, bool includeAllergens = false)
            {
                await InitAsync();
                // מחזיר את כל המנות ששייכות למסעדה ספציפית
                return await _database!.Table<Dish>()
                    .Where(d => d.RestaurantId == restaurantId)
                    .ToListAsync();
            }

            public async Task<Dish?> GetDishByIdAsync(int dishId, bool includeAllergens = true)
            {
                await InitAsync();
                return await _database!.Table<Dish>().FirstOrDefaultAsync(d => d.DishId == dishId);
            }

            public async Task<int> SaveDishAsync(Dish dish)
            {
                await InitAsync();
                if (dish.DishId != 0)
                    return await _database!.UpdateAsync(dish);
                else
                    return await _database!.InsertAsync(dish);
            }

            public async Task<int> DeleteDishAsync(Dish dish)
            {
                await InitAsync();

                // מוחקים קודם את האלרגנים המקושרים למנה בטבלה המקשרת
                var dishAllergens = await _database!.Table<DishAllergen>()
                    .Where(da => da.DishId == dish.DishId)
                    .ToListAsync();

                foreach (var item in dishAllergens)
                    await _database.DeleteAsync(item);

                return await _database.DeleteAsync(dish);
            }

            
            // קשרי גומלין: אלרגנים במנה
            
        public async Task<List<Allergen>> GetAllergensForDishAsync(int dishId)
            {
                await InitAsync();

                var links = await _database!.Table<DishAllergen>()
                    .Where(da => da.DishId == dishId)
                    .ToListAsync();

                var allergenIds = links.Select(l => l.AllergenId).ToList();

                return await _database.Table<Allergen>()
                    .Where(a => allergenIds.Contains(a.AllergenId))
                    .ToListAsync();
            }

            public async Task<int> AddDishAllergenAsync(int dishId, int allergenId)
            {
                await InitAsync();

                var existing = await _database!.Table<DishAllergen>()
                    .FirstOrDefaultAsync(da => da.DishId == dishId && da.AllergenId == allergenId);

                if (existing is not null)
                    return 0;

                return await _database.InsertAsync(new DishAllergen
                {
                    DishId = dishId,
                    AllergenId = allergenId
                });
            }

            public async Task<int> RemoveDishAllergenAsync(int dishId, int allergenId)
            {
                await InitAsync();

                var existing = await _database!.Table<DishAllergen>()
                    .FirstOrDefaultAsync(da => da.DishId == dishId && da.AllergenId == allergenId);

                if (existing is null)
                    return 0;

                return await _database.DeleteAsync(existing);
            }

            
            // פונקציות סינון מיוחדות- הלוגיקה המרכזית

            public async Task<List<Dish>> GetSafeDishesForUserAsync(int restaurantId, int userId)
            {
                await InitAsync();

                // מציאה איזה אלרגיות יש למשתמשת
                var userLinks = await _database!.Table<UserAllergen>()
                    .Where(ua => ua.UserId == userId)
                    .ToListAsync();
            // הופך לאוסף ייחודי ללא כפילויות ולחיפוש מיידי ומהיר בלולאה למטה
            var userAllergenIds = userLinks.Select(ua => ua.AllergenId).ToHashSet();

                // מביאים את כל המנות של המסעדה
                var allDishes = await GetDishesByRestaurantAsync(restaurantId);
                var safeDishes = new List<Dish>();

                // עוברים מנה- מנה ובודקים אם יש בה אלרגן שמסוכן למשתמשת
                foreach (var dish in allDishes)
                {
                    var dishLinks = await _database.Table<DishAllergen>()
                        .Where(da => da.DishId == dish.DishId)
                        .ToListAsync();

                // בודק במהירות האם לפחות אחד מהאלרגנים במנה מופיע ברשימת האלרגנים של המשתמשת
                bool isDangerous = dishLinks.Any(da => userAllergenIds.Contains(da.AllergenId));

                    // אם המנה בטוחה מוסיפים אותה לרשימה
                    if (!isDangerous)
                    {
                        safeDishes.Add(dish);
                    }
                }

                return safeDishes;
            }

        public async Task<int> GetSafeDishesCountForRestaurantAsync(int restaurantId, int userId)
        {
            await InitAsync();
            string query = @"
        SELECT COUNT(*) 
        FROM Dishes d
        WHERE d.RestaurantId = ?
          AND d.DishId NOT IN (
              SELECT da.DishId 
              FROM DishAllergens da
              INNER JOIN UserAllergens ua ON da.AllergenId = ua.AllergenId
              WHERE ua.UserId = ?
          )";
            return await _database.ExecuteScalarAsync<int>(query, restaurantId, userId);
        }


        public async Task<bool> IsDishSafeForUserAsync(int dishId, int userId)
            {
                await InitAsync();

                // שולפים את האלרגנים של המשתמשת
                var userLinks = await _database!.Table<UserAllergen>()
                    .Where(ua => ua.UserId == userId)
                    .ToListAsync();
                var userAllergenIds = userLinks.Select(ua => ua.AllergenId).ToHashSet();

                // שולפים את האלרגנים של המנה
                var dishLinks = await _database.Table<DishAllergen>()
                    .Where(da => da.DishId == dishId)
                    .ToListAsync();

                // מחזירים אמת רק אם אין אף אלרגן משותף בין המנה למשתמשת
                return !dishLinks.Any(da => userAllergenIds.Contains(da.AllergenId));
            }

        // שאילתת אגריגציה ספירה הסופרת כמה מנות בטוחות לאכילה יש למשתמשת במסעדה מסוימת
       
    }
    }

