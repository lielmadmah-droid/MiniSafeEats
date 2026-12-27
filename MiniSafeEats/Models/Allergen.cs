using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSafeEats.Models
{
    [Table("Allergens")]
    public class Allergen
    {
        [PrimaryKey, AutoIncrement]
        public int AllergenId { get; set; }
        public string Name { get; set; }
    }
}
