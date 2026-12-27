using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSafeEats.Models
{
    [Table("DishAllergens")]
    public class DishAllergen
    {
        [PrimaryKey, AutoIncrement]
        public int DishAllergenId { get; set; }
        public int DishId { get; set; }
        public int AllergenId { get; set; }
    }
}
