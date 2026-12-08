using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ProcessButton_Click(object sender, RoutedEventArgs e)
        {
            string word = InputTextBox.Text;

            int count = 0;
            string positions = "";

            for (int i = 0; i < word.Length; i++)
            {
                if (word[i] == 'і')
                {
                    count++;

                    if (positions != "")
                        positions += ", ";

                    positions += (i + 1).ToString();
                }
            }

            ResultTextBlock.Text =
                "Кількість літер «і»: " + count +
                "\nПозиції: " +
                (count > 0 ? positions : "літеру не знайдено");
        }
    }
}
