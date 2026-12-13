using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSafeEats.Models
{
    public class DishAllergen
    {
        public int DishAllergenId { get; set; }
        public int DishId { get; set; }
        public int AllergenId { get; set; }
    }
}
