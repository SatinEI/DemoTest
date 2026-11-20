using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WpfApp1;

internal static class ProductPhotos
{
    private const int MaxWidth = 300;
    private const int MaxHeight = 200;

    public static BitmapSource Placeholder { get; } = new BitmapImage(
        new Uri("pack://application:,,,/WpfApp1;component/Assets/picture.png"));

    public static BitmapSource Display(string? relativePath)
    {
        var path = Resolve(relativePath);
        if (path is null)
            return Placeholder;

        try
        {
            return Decode(path);
        }
        catch (Exception error) when (IsPhotoError(error))
        {
            return Placeholder;
        }
    }

    public static BitmapSource ReadSelected(string path)
    {
        var original = Decode(path);
        var scale = Math.Min((double)MaxWidth / original.PixelWidth, (double)MaxHeight / original.PixelHeight);
        if (scale >= 1)
            return original;

        var resized = new TransformedBitmap(original, new ScaleTransform(scale, scale));
        resized.Freeze();
        return resized;
    }

    public static string Save(BitmapSource photo)
    {
        var relativePath = $"Photos/{Guid.NewGuid():N}.png";
        var path = Resolve(relativePath) ?? throw new IOException("Папка фотографий недоступна.");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        try
        {
            using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(photo));
            encoder.Save(stream);
        }
        catch
        {
            TryDelete(relativePath);
            throw;
        }

        return relativePath;
    }

    public static bool TryDelete(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            return true;

        var path = Resolve(relativePath);
        if (path is null)
            return false;

        try
        {
            File.Delete(path);
            return true;
        }
        catch (DirectoryNotFoundException)
        {
            return true;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    public static string? Resolve(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            return null;

        var components = relativePath.Trim().Replace('\\', '/').Split('/');
        if (components.Length != 1 &&
            !(components.Length == 2 && components[0].Equals("Photos", StringComparison.OrdinalIgnoreCase)))
            return null;

        var name = components[^1];
        if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
            !new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".webp" }
                .Contains(Path.GetExtension(name), StringComparer.OrdinalIgnoreCase))
            return null;

        var root = AppContext.BaseDirectory;
        try
        {
            if (components.Length == 2)
            {
                root = Path.Combine(root, "Photos");
                if (IsLink(root))
                    return null;
            }
            var path = Path.Combine(root, name);
            return IsLink(path) ? null : path;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return null;
        }
    }

    public static bool IsPhotoError(Exception error) =>
        error is IOException or UnauthorizedAccessException or NotSupportedException or ArgumentException
            or InvalidOperationException or FormatException or System.Runtime.InteropServices.COMException;

    private static bool IsLink(string path)
    {
        try
        {
            return (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0;
        }
        catch (FileNotFoundException)
        {
            return false;
        }
        catch (DirectoryNotFoundException)
        {
            return false;
        }
    }

    private static BitmapSource Decode(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
        if (stream.Length > 20 * 1024 * 1024)
            throw new IOException("Размер файла превышает 20 МБ.");

        // OnLoad copies the pixels before the stream is closed.
        var bitmap = new BitmapImage();
        bitmap.BeginInit();
        bitmap.CacheOption = BitmapCacheOption.OnLoad;
        bitmap.StreamSource = stream;
        bitmap.EndInit();
        bitmap.Freeze();
        return bitmap;
    }
}
