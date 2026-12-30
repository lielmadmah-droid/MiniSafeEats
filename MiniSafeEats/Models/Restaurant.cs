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
        
        [Ignore]
        public int SafeDishesCount { get; set; }
        
        [Ignore]
        public string SafeDishesText => SafeDishesCount switch
        {
            0 => "אין מנות בטוחות עבורך",
            1 => "מנה בטוחה אחת עבורך",
            _ => $"{SafeDishesCount} מנות בטוחות עבורך"
        };

        //יהיה רלוונטי לפרוייקט הגדול שיהיה שימוש חיצוני בגוגל מפות
        //public double Latitude { get; set; }  
        //public double Longitude { get; set; }
    }
}
