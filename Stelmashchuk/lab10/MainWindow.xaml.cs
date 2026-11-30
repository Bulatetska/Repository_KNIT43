using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace lab10
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private string userName = string.Empty;
        private string greetingMessage = string.Empty;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        public string UserName
        {
            get => userName;
            set
            {
                if (userName != value)
                {
                    userName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string GreetingMessage
        {
            get => greetingMessage;
            set
            {
                if (greetingMessage != value)
                {
                    greetingMessage = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            string trimmedName = UserName.Trim();
            GreetingMessage = string.IsNullOrEmpty(trimmedName)
                ? "Будь ласка, введіть своє ім'я."
                : $"Привіт, {trimmedName}!";
        }

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
