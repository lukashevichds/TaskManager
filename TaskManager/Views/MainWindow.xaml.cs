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

namespace TaskManager
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (TextBox_TextChanged_1 == "" || TextBox_TextChanged_1.Text.Length < 3 || TextBox_TextChanged.Text.Length < 3)
            {
                string login = TextBox_TextChanged_1.Text;
                string password = TextBox_TextChanged_1.Text;

                if (login == "danila" && password == "123")
                {
                    Vibor_Goroda vibor_goroda = new Vibor_Goroda();
                    vibor_goroda.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Данного пользователя не существует");
                }
            }
        }

        private void TextBox_TextChanged_1(object sender, TextChangedEventArgs e)
        {
            TextBox TextBox_TextChanged_1 = new TextBox();
        }

        private void PasswordBox(object sender, RoutedEventArgs e)
        {
            TextBox TextBox_TextChanged = new TextBox();
            TextBox_TextChanged.PasswordChar = '*';
            TextBox_TextChanged.UseSystemPasswordChar = true;
        }
    }
}