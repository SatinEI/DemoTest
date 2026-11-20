using Microsoft.Data.SqlClient;
using System.Windows;

namespace WpfApp1;

public partial class MainWindow : Window
{
    public MainWindow() => InitializeComponent();

    private void SignIn_Click(object sender, RoutedEventArgs e)
    {
        var login = LoginBox.Text.Trim();
        var password = PasswordBox.Password;
        if (login.Length == 0 || password.Length == 0)
        {
            LoginError.Text = "Введите логин и пароль.";
            return;
        }

        try
        {
            using var db = new TestdeSatineiContext();
            var user = db.Users.SingleOrDefault(u => u.Login == login);
            if (user is null || user.Password != password)
            {
                LoginError.Text = "Неверный логин или пароль.";
                PasswordBox.Clear();
                return;
            }

            ShowCatalog(user);
        }
        catch (SqlException)
        {
            LoginError.Text = "Не удалось подключиться к Demoex_1.";
        }
        catch (InvalidOperationException error)
        {
            LoginError.Text = error.Message;
        }
    }

    private void Guest_Click(object sender, RoutedEventArgs e) => ShowCatalog(null);

    private void ShowCatalog(User? user)
    {
        var catalog = new ShoeListWindow(user);
        catalog.Show();
        Close();
    }
}
