using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace MiniSafeEats.ViewModels
{
    //משמש לרענון אוטומטי כשמשהו משתנה
    public class baseViewModels: INotifyPropertyChanged
    {
        private bool _isLoading;
        private string _title = string.Empty;

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                if (_isLoading == value) return;
                _isLoading = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsNotLoading));
            }
        }

        public bool IsNotLoading => !IsLoading;

        public string Title
        {
            get => _title;
            set
            {
                if (_title == value) return;
                _title = value;
                OnPropertyChanged();
            }
        }
        //כל מי שנרשם אליו יודע שהוא צריך לרענן את עצמו ולהציג את הערך החדש. סימן שאלה=יכול להיות נל
        public event PropertyChangedEventHandler? PropertyChanged;
        //מימוש האבנט
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }


}

