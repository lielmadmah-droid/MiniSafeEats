using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSafeEats
{
    //הגדרות החיבור לקובץ אס קיו אל לייט
    //סטטי בשביל שלא יצטרכו להגדיר משתנה ורק אז לגשת לתכונות
    public static class constants
    {
        //שם הקובץ של אס קיו אל לייט
        public const string DatabaseFilename = "MiniSafeEats.db3";
        //מגדיר הרשאות קריאה וכתיבה, יצירה וגישה במקביל יעילה לקובץ אס קיו אל לייט
        public const SQLiteOpenFlags Flags = SQLiteOpenFlags.ReadWrite |SQLiteOpenFlags.Create |SQLiteOpenFlags.SharedCache;
        //מגדיר את הנתיב לקובץ אס קיו אל לייט, משתמש במשתנה סטטי של מערכת הקבצים של אפליקציה
        public static string DatabasePath => Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);

    }
}
