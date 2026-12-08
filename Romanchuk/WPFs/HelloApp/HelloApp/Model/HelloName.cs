using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HelloApp.Model
{
    public class HelloName : INotifyPropertyChanged
    {
        private string? name;
        private string? namePlusHello;

        public string? Name
        {
            get { return name; }
            set
            {
                if (name == value)
                {
                    return;
                }

                name = value;
                NamePlusHello = $"Привіт, {value}!";
                OnPropertyChanged("NamePlusHello");
            }
        }

        public string? NamePlusHello
        {
            get { return namePlusHello; }
            private set
            {
                if (namePlusHello == value)
                {
                    return;
                }

                namePlusHello = value;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
