using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SimpleLoginApp
{
    /// <summary>
    /// Логика взаимодействия для LoginView.xaml
    /// </summary>
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (TextBox.Text== "student" && PasswordBox.Text== "pass123")
            {
                MessageBox.Show($"Добро пожаловать! {TextBox.Text}");
                TextBox.Text = "";
                PasswordBox.Text = "";
            }
            else
            {
                MessageBox.Show("Неверные данные");
            }
        }
    }
}
