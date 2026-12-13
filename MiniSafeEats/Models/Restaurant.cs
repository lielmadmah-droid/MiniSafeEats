using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSafeEats.Models
{
    internal class Restaurant
    {
        internal int RestaurantId { get; set; }
        internal string Name { get; set; }
        internal string Address { get; set; }
        internal string PhoneNumber { get; set; }

        //יהיה רלוונטי לפרוייקט הגדול שיהיה שימוש חיצוני בגוגל מפות
        //internal double Latitude { get; set; }  
        //internal double Longitude { get; set; }
    }
}
