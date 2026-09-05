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
            var login = LoginBox.Text;
            var password = PasswordBox.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Не все данные заполнены","Ошибка",MessageBoxButton.OK,MessageBoxImage.Exclamation);
                return;
            }
            using var context = new TestdeSatineiContext();
            var user = context.Users.FirstOrDefault(u =>
                                    u.Login == login &&
                                    u.Password == password);

            if (user is null)
            {
                MessageBox.Show("Пользователь не найден","Ошибка",MessageBoxButton.OK,MessageBoxImage.Error);
            }

            if (user.RoleId is null)
            {
                MessageBox.Show("Роль пользователя не найдена");
            }

            var window = new ShoeListWindow(user);
            window.Show();
            Close();

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var window = new ShoeListWindow(null);
            window.Show();
            Close();
        }
    }
}