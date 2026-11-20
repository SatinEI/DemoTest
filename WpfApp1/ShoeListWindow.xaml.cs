using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace WpfApp1;

public partial class ShoeListWindow : Window
{
    private readonly ObservableCollection<Product> _products = [];
    private readonly CollectionViewSource _source;
    private readonly bool _isAdmin;

    public ICollectionView Products { get; }

    internal ShoeListWindow(User? user)
    {
        InitializeComponent();
        _isAdmin = user?.RoleId == 1;
        UserInfo.Text = user?.FullName ?? "Гость";
        AddButton.Visibility = _isAdmin ? Visibility.Visible : Visibility.Collapsed;
        SearchTools.Visibility = user?.RoleId is 1 or 2 ? Visibility.Visible : Visibility.Collapsed;

        _source = new CollectionViewSource { Source = _products };
        _source.Filter += FilterProduct;
        Products = _source.View;
        DataContext = this;
        ReloadProducts();
    }

    private void ReloadProducts()
    {
        try
        {
            using var db = new TestdeSatineiContext();
            var products = db.Products.Include(p => p.Category).Include(p => p.Manufacturer)
                .Include(p => p.Provider).OrderBy(p => p.Id).ToList();
            _products.Clear();
            foreach (var product in products)
                _products.Add(product);
        }
        catch (SqlException)
        {
            MessageBox.Show("Не удалось загрузить товары из Demoex_1.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (InvalidOperationException error)
        {
            MessageBox.Show(error.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void FilterProduct(object sender, FilterEventArgs e)
    {
        if (e.Item is not Product product)
            return;

        var words = SearchBox.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var text = string.Join(" ", product.Article, product.Name, product.Description, product.Unit,
            product.Category?.Name, product.Manufacturer?.Name, product.Provider?.Name);
        e.Accepted = words.All(word => text.Contains(word, StringComparison.CurrentCultureIgnoreCase));
    }

    private void Search_Changed(object sender, TextChangedEventArgs e) => Products?.Refresh();

    private void Add_Click(object sender, RoutedEventArgs e) => OpenEditor(null);

    private void Product_Click(object sender, MouseButtonEventArgs e)
    {
        if (sender is ListBoxItem { Content: Product product })
            OpenEditor(product);
    }

    private void Items_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && _isAdmin && ItemsControl.SelectedItem is Product product)
        {
            e.Handled = true;
            OpenEditor(product);
        }
    }

    private void OpenEditor(Product? product)
    {
        if (!_isAdmin)
            return;

        try
        {
            var editor = new ProductEditor(product) { Owner = this };
            if (editor.ShowDialog() == true)
                ReloadProducts();
        }
        catch (Exception error) when (error is SqlException or InvalidOperationException)
        {
            MessageBox.Show(this, "Не удалось открыть форму товара. Проверьте подключение к базе.",
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void SignOut_Click(object sender, RoutedEventArgs e)
    {
        new MainWindow().Show();
        Close();
    }
}
