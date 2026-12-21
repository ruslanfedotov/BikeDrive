using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace BikeDrive
{
    // Общие методы: текущий пользователь, сообщения, работа с изображениями
    public static class Helper
    {
        public const string AdminRole = "Администратор";
        public const string ManagerRole = "Менеджер";
        public const string PlaceholderPath = "images\\picture.png";
        public const int MaxPhotoWidth = 300;
        public const int MaxPhotoHeight = 200;

        // null означает гостя
        public static User CurrentUser;

        public static bool IsAdmin
        {
            get { return CurrentUser != null && CurrentUser.Role.Name == AdminRole; }
        }

        public static bool IsManager
        {
            get { return CurrentUser != null && CurrentUser.Role.Name == ManagerRole; }
        }

        // Менеджер и администратор: поиск, сортировка, фильтрация, заказы
        public static bool IsStaff
        {
            get { return IsAdmin || IsManager; }
        }

        public static string BaseDirectory
        {
            get { return AppDomain.CurrentDomain.BaseDirectory; }
        }

        // Собирает тексты всех вложенных ошибок: в самой глубокой обычно указана настоящая причина
        public static string GetFullMessage(Exception ex)
        {
            var text = new System.Text.StringBuilder();
            while (ex != null)
            {
                text.AppendLine(ex.Message);
                ex = ex.InnerException;
            }
            return text.ToString();
        }

        // ---------- Сообщения ----------
        public static void ShowInfo(string text)
        {
            MessageBox.Show(text, "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public static void ShowWarning(string text)
        {
            MessageBox.Show(text, "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        public static void ShowError(string text)
        {
            MessageBox.Show(text, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public static bool Confirm(string text)
        {
            var result = MessageBox.Show(text, "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            return result == MessageBoxResult.Yes;
        }

        // ---------- Изображения ----------
        // Загружает картинку из файла, при отсутствии файла возвращает заглушку.
        // Файл читается целиком, чтобы потом его можно было удалить или заменить.
        public static ImageSource LoadImage(string relativePath)
        {
            string fullPath = Path.Combine(BaseDirectory, PlaceholderPath);
            if (!string.IsNullOrWhiteSpace(relativePath))
            {
                string photoPath = Path.Combine(BaseDirectory, relativePath);
                if (File.Exists(photoPath))
                {
                    fullPath = photoPath;
                }
            }
            return LoadImageFromFile(fullPath);
        }

        public static ImageSource LoadImageFromFile(string fullPath)
        {
            var image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
            image.UriSource = new Uri(fullPath, UriKind.Absolute);
            image.EndInit();
            image.Freeze();
            return image;
        }

        // Уменьшает фото до 300x200 (с сохранением пропорций),
        // сохраняет в папку images рядом с приложением и возвращает относительный путь
        public static string SavePhoto(string sourceFile)
        {
            string relativePath = "images\\" + Guid.NewGuid().ToString("N") + ".jpg";
            string targetPath = Path.Combine(BaseDirectory, relativePath);
            Directory.CreateDirectory(Path.GetDirectoryName(targetPath));

            using (var source = System.Drawing.Image.FromFile(sourceFile))
            {
                double scale = Math.Min((double)MaxPhotoWidth / source.Width, (double)MaxPhotoHeight / source.Height);
                if (scale > 1)
                {
                    scale = 1;
                }
                int width = Math.Max(1, (int)(source.Width * scale));
                int height = Math.Max(1, (int)(source.Height * scale));

                using (var bitmap = new System.Drawing.Bitmap(width, height))
                using (var graphics = System.Drawing.Graphics.FromImage(bitmap))
                {
                    graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    graphics.DrawImage(source, 0, 0, width, height);
                    bitmap.Save(targetPath, System.Drawing.Imaging.ImageFormat.Jpeg);
                }
            }
            return relativePath;
        }

        // Удаляет старое фото товара из папки приложения
        public static void DeletePhoto(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                return;
            }
            try
            {
                string fullPath = Path.Combine(BaseDirectory, relativePath);
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }
            }
            catch (IOException)
            {
                // Файл занят - оставляем его, это не влияет на работу приложения
            }
        }
    }
}
