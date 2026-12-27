using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSafeEats.Models
{
    [Table("UserAllergens")]
    public class UserAllergen
    {
        [PrimaryKey, AutoIncrement]
        public int UserAllergenId { get; set; }
        public int UserId { get; set; }
        public int AllergenId { get; set; }
    }
}
