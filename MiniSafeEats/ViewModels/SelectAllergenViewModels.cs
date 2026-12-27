using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSafeEats.ViewModels
{
    public class SelectAllergenViewModels:baseViewModels
    {
        // מחלקת עזר להצגת אלרגן עם תיבת סימון במסך ההרשמה
        
            public int AllergenId { get; set; }
            public string Name { get; set; } = string.Empty;

            private bool _isSelected;
            public bool IsSelected
            {
                get => _isSelected;
                set
                {
                    _isSelected = value;
                    OnPropertyChanged();
                }
            }
    }
}

