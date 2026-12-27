using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSafeEats.Models
{
    [Table("Restaurants")]
    public class Restaurant
    {
        [PrimaryKey, AutoIncrement]
        public int RestaurantId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }

        //יהיה רלוונטי לפרוייקט הגדול שיהיה שימוש חיצוני בגוגל מפות
        //public double Latitude { get; set; }  
        //public double Longitude { get; set; }
    }
}
