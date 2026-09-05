using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для ShoeListWindow.xaml
    /// </summary>
    public partial class ShoeListWindow : Window
    {
        private int RoleId = 0;
        private CollectionViewSource collectionViewSource;
        private ObservableCollection<Product> Products = [];
        public ShoeListWindow(User? currentUser = null)
        {
            InitializeComponent();

            if (currentUser == null)
            {
                UserInfo.Text = "Гость";
            }
            else
            {
                UserInfo.Text = currentUser.FullName;
                RoleId = currentUser.RoleId.Value;
                if (RoleId > 1)
                {
                    //Сортировка/Фильтр/Поиск
                }
                if (RoleId == 3)
                {
                    //Показать кнопку Добавить
                }

                collectionViewSource = new()
                {
                    Source = Products
                };
                collectionViewSource.Filter += ItemsFilter; ;
                ItemsControl.ItemsSource = collectionViewSource.View;

                LoadItems();
            }
        }

        private void ItemsFilter(object sender, FilterEventArgs e)
        {
            e.Accepted = true;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var loginwidnow = new MainWindow();
            loginwidnow.Show();
            Close();
        }

        private void LoadItems()
        {
            using var context = new TestdeSatineiContext();

            Products.Clear();
            var items = context.Products
                .Include(p => p.Manufacturer)
                .Include(p => p.Provider)
                .Include(p => p.Category);
            foreach (var item in items)
            {
                Products.Add(item);
            }
        }
    }
}
