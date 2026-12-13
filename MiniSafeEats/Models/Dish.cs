using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSafeEats.Models
{
    internal class Dish
    {
        internal int DishId { get; set; }
        internal int RestaurantId { get; set; }
        internal string Name { get; set; }
        internal string Description { get; set; }
        internal decimal Price { get; set; }
        internal string Category { get; set; }
    }
}
