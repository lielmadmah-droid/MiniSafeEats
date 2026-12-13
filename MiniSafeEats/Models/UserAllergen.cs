using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSafeEats.Models
{
    public class UserAllergen
    {
        public int UserAllergenId { get; set; }
        public int UserId { get; set; }
        public int AllergenId { get; set; }
    }
}
