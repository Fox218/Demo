using ShoeStore.Models;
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
using System.Windows.Shapes;

namespace ShoeStore
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            // Если в авторизации будет ошибка, будет вызван блок catch 
            try
            {
                string login = EnterLogin.Text;
                string password = EnterPassword.Password;

                User_ user = AppConnect.entities.User_.FirstOrDefault(u => u.login == login && u.password == password);

                if (user != null)
                {
                    MessageBox.Show("Неправильный пароль или логин");

                }
                else 
                {
                    // Передаем найденного пользователя в статическое (общие для всех) поле
                    AppConnect.CurrentUser = user;

                    MainWindow mainWindow = new MainWindow();
                    mainWindow.Show();
                    Close();
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);   
            }
        }
    }
}
