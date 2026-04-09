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

namespace ShoeStore
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            if (AppConnect.CurrentUser != null)
            {
                string role = AppConnect.CurrentUser.Role_.name;
                if (role == "Администратор" || role == "Менеджнр")
                {
                    TestField.Text = $"Пользователь {AppConnect.CurrentUser.name} - {role}";
                }
                else if (role == "Авторизированный клиент")
                {
                    TestField.Text = "Ты ничего не можешь делать тут, проваливай";
                }

            }
        }
    }
}
