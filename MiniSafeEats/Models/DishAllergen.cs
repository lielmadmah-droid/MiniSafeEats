using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSafeEats.Models
{
    internal class DishAllergen
    {
        internal int DishAllergenId { get; set; }
        internal int DishId { get; set; }
        internal int AllergenId { get; set; }
    }
}
