using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSafeEats.Models
{
    [Table("Dishes")]
    public class Dish
    {
        [PrimaryKey, AutoIncrement]
        public int DishId { get; set; }
        public int RestaurantId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
    }
}
