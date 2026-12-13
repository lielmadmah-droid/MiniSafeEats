using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSafeEats.Models
{
    internal class UserAllergen
    {
        internal int UserAllergenId { get; set; }
        internal int UserId { get; set; }
        internal int AllergenId { get; set; }
    }
}
