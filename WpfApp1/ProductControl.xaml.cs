using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfApp1;

public partial class ProductControl : UserControl
{
    public ProductControl() => InitializeComponent();

    private void Product_Changed(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is not Product product)
            return;

        var discount = product.CurrentDiscount ?? 0;
        var price = product.Price ?? 0;
        var discounted = discount > 0 && price > 0;
        Photo.Source = ProductPhotos.Display(product.PhotoPath);
        OriginalPrice.Visibility = discounted ? Visibility.Visible : Visibility.Collapsed;
        OriginalPrice.Text = $"{price:N2} ₽";
        CurrentPrice.Text = $"{price * (1 - (decimal)discount / 100):N2} ₽";
        var count = product.Count ?? 0;
        Stock.Text = count == 0 ? "Количество на складе: 0 (нет в наличии)" : $"Количество на складе: {count:0.##}";
        Discount.Text = $"{discount:0.##}";
        Card.Background = discount > 15 ? (Brush)FindResource("DiscountBackground") : Brushes.White;
        Foreground = discount > 15 ? Brushes.White : Brushes.Black;
    }
}
