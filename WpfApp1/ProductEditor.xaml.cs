using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System.Data;
using System.Globalization;
using System.Windows;
using System.Windows.Media.Imaging;

namespace WpfApp1;

public partial class ProductEditor : Window
{
    private readonly Product? _original;
    private BitmapSource? _photo;
    private bool _removePhoto;

    internal ProductEditor(Product? product)
    {
        InitializeComponent();
        _original = product;
        Title = product is null ? "Добавление товара" : "Редактирование товара";

        using var db = new TestdeSatineiContext();
        CategoryBox.ItemsSource = db.ProductCategories.OrderBy(x => x.Name).ToList();
        ManufacturerBox.ItemsSource = db.Companies.OrderBy(x => x.Name).ToList();
        SupplierBox.ItemsSource = db.Suppliers.OrderBy(x => x.Name).ToList();
        UnitBox.Text = product?.Unit ?? "шт.";
        StockBox.Text = (product?.Count ?? 0).ToString("0.##");
        DiscountBox.Text = (product?.CurrentDiscount ?? 0).ToString("0.##");

        if (product is null)
            return;

        ProductId.Text = $"ID товара: {product.Id}";
        ProductId.Visibility = DeleteProductButton.Visibility = PhotoFields.Visibility = Visibility.Visible;
        ArticleBox.Text = product.Article ?? "";
        NameBox.Text = product.Name ?? "";
        DescriptionBox.Text = product.Description ?? "";
        PriceBox.Text = product.Price?.ToString("0.##") ?? "";
        CategoryBox.SelectedValue = product.CategoryId;
        ManufacturerBox.SelectedValue = product.ManufacturerId;
        SupplierBox.SelectedValue = product.ProviderId;
        Preview.Source = ProductPhotos.Display(product.PhotoPath);
        RemovePhotoButton.IsEnabled = !string.IsNullOrWhiteSpace(product.PhotoPath);
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        var article = ArticleBox.Text.Trim();
        var name = NameBox.Text.Trim();
        var unit = UnitBox.Text.Trim();
        if (article.Length == 0 || name.Length == 0 || unit.Length == 0)
        {
            ShowError("Заполните артикул, наименование и единицу измерения.");
            return;
        }

        if (CategoryBox.SelectedValue is not int categoryId ||
            ManufacturerBox.SelectedValue is not int manufacturerId ||
            SupplierBox.SelectedValue is not int supplierId)
        {
            ShowError("Выберите категорию, производителя и поставщика.");
            return;
        }

        if (!TryReadDecimal(PriceBox.Text, out var price) || price < 0 ||
            price > 999_999_999_999.99m || decimal.Round(price, 2) != price)
        {
            ShowError("Введите неотрицательную цену с точностью до двух знаков после запятой.");
            return;
        }

        if (!int.TryParse(StockBox.Text, out var stock) || stock < 0 ||
            !TryReadDecimal(DiscountBox.Text, out var discount) || discount < 0 ||
            discount > 100 || decimal.Round(discount, 2) != discount)
        {
            ShowError("Введите целый неотрицательный остаток и скидку от 0 до 100%.");
            return;
        }

        string? newPhoto = null;
        try
        {
            using var db = new TestdeSatineiContext();
            using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
            var product = _original is null
                ? new Product { Id = checked((db.Products.Max(p => (int?)p.Id) ?? 0) + 1) }
                : FindProduct(db);

            if (db.Products.Any(p => p.Id != product.Id && p.Article == article))
            {
                ShowError("Этот артикул уже используется.");
                return;
            }

            var oldPhoto = product.PhotoPath;
            var removeOld = (_photo is not null || _removePhoto) && HasOwnPhoto(db, product);
            if (_photo is not null)
                newPhoto = ProductPhotos.Save(_photo);

            product.Article = article;
            product.Name = name;
            product.Description = DescriptionBox.Text.Trim();
            product.CategoryId = categoryId;
            product.ManufacturerId = manufacturerId;
            product.ProviderId = supplierId;
            product.Price = price;
            product.Unit = unit;
            product.Count = stock;
            product.CurrentDiscount = (double)discount;
            product.PhotoPath = newPhoto ?? (_removePhoto ? null : oldPhoto);

            if (_original is null)
                db.Products.Add(product);

            try
            {
                db.SaveChanges();
            }
            catch
            {
                ProductPhotos.TryDelete(newPhoto);
                throw;
            }

            transaction.Commit();
            if (removeOld)
                DeletePhoto(oldPhoto);
            DialogResult = true;
        }
        catch (Exception error) when (error is SqlException or DbUpdateException || ProductPhotos.IsPhotoError(error))
        {
            ShowError(error is InvalidOperationException ? error.Message :
                "Не удалось сохранить товар. Проверьте подключение к базе и доступ к файлу фото.");
        }
    }

    private void DeleteProduct_Click(object sender, RoutedEventArgs e)
    {
        if (_original is null || MessageBox.Show(this, $"Удалить товар «{_original.Name}»?",
                "Удаление товара", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) != MessageBoxResult.Yes)
            return;

        try
        {
            using var db = new TestdeSatineiContext();
            using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
            var product = FindProduct(db);
            if (db.OrderProducts.Any(item => item.ProductId == product.Id))
            {
                ShowError("Товар входит в заказ. Удалить его нельзя.");
                return;
            }

            var removePhoto = HasOwnPhoto(db, product);
            db.Products.Remove(product);
            db.SaveChanges();
            transaction.Commit();
            if (removePhoto)
                DeletePhoto(product.PhotoPath);
            DialogResult = true;
        }
        catch (Exception error) when (error is SqlException or DbUpdateException or InvalidOperationException)
        {
            ShowError(error is InvalidOperationException ? error.Message : "Не удалось удалить товар из базы.");
        }
    }

    private Product FindProduct(TestdeSatineiContext db)
    {
        var product = db.Products.Find(_original!.Id);
        if (product is null || product.Article != _original.Article)
            throw new InvalidOperationException("Товар изменился или удалён. Откройте его заново.");

        return product;
    }

    private static bool HasOwnPhoto(TestdeSatineiContext db, Product product) =>
        !string.IsNullOrWhiteSpace(product.PhotoPath) &&
        !db.Products.Any(p => p.Id != product.Id && p.PhotoPath == product.PhotoPath);

    private void ChoosePhoto_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Title = "Выбор фото", Filter = "Фото|*.jpg;*.jpeg;*.png;*.bmp;*.gif" };
        if (dialog.ShowDialog(this) != true)
            return;

        try
        {
            _photo = ProductPhotos.ReadSelected(dialog.FileName);
            _removePhoto = false;
            Preview.Source = _photo;
            RemovePhotoButton.IsEnabled = true;
            PhotoStatus.Text = $"Выбрано фото {_photo.PixelWidth} × {_photo.PixelHeight}";
        }
        catch (Exception error) when (ProductPhotos.IsPhotoError(error))
        {
            ShowError("Не удалось открыть фото. Выберите исправный файл изображения.");
        }
    }

    private void RemovePhoto_Click(object sender, RoutedEventArgs e)
    {
        _photo = null;
        _removePhoto = true;
        Preview.Source = ProductPhotos.Placeholder;
        RemovePhotoButton.IsEnabled = false;
        PhotoStatus.Text = "Фото будет удалено при сохранении.";
    }

    private void DeletePhoto(string? path)
    {
        if (!ProductPhotos.TryDelete(path))
            MessageBox.Show(this, "Изменение сохранено. Не удалось удалить старый файл фото.",
                "Файл фотографии", MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    private void ShowError(string text)
    {
        EditorError.Text = text;
        EditorError.Visibility = Visibility.Visible;
    }

    private static bool TryReadDecimal(string text, out decimal value) =>
        decimal.TryParse(text.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture, out value);
}
