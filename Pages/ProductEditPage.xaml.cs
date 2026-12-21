using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;

namespace BikeDrive.Pages
{
    public partial class ProductEditPage : Page
    {
        private Product product;
        private string chosenPhotoFile;

        // product = null означает добавление нового товара
        public ProductEditPage(Product product)
        {
            InitializeComponent();
            this.product = product;

            var db = Entities.GetContext();
            CategoryComboBox.ItemsSource = db.Categories.OrderBy(c => c.Name).ToList();
            SupplierComboBox.ItemsSource = db.Suppliers.OrderBy(s => s.Name).ToList();
            ManufacturerComboBox.ItemsSource = db.Manufacturers.OrderBy(m => m.Name).ToList();

            if (product == null)
            {
                Title = "Добавление товара";
                IdPanel.Visibility = Visibility.Collapsed;
                PhotoImage.Source = Helper.LoadImage(null);
                return;
            }

            Title = "Редактирование товара";
            FillFields();
        }

        // Все поля заполняются данными товара из БД
        private void FillFields()
        {
            IdTextBox.Text = product.ProductId.ToString();
            NameTextBox.Text = product.Name;
            ArticleTextBox.Text = product.Article;
            DescriptionTextBox.Text = product.Description;
            PriceTextBox.Text = product.Price.ToString("0.00");
            UnitTextBox.Text = product.Unit;
            StockTextBox.Text = product.StockQuantity.ToString();
            DiscountTextBox.Text = product.Discount.ToString();
            PhotoImage.Source = Helper.LoadImage(product.Photo);

            CategoryComboBox.SelectedItem = ((System.Collections.Generic.IEnumerable<Category>)CategoryComboBox.ItemsSource)
                .First(c => c.CategoryId == product.CategoryId);
            SupplierComboBox.SelectedItem = ((System.Collections.Generic.IEnumerable<Supplier>)SupplierComboBox.ItemsSource)
                .First(s => s.SupplierId == product.SupplierId);
            ManufacturerComboBox.SelectedItem = ((System.Collections.Generic.IEnumerable<Manufacturer>)ManufacturerComboBox.ItemsSource)
                .First(m => m.ManufacturerId == product.ManufacturerId);
        }

        private void Digits_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9]+$");
        }

        private void Decimal_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9,]+$");
        }

        private void ChoosePhotoButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
            if (dialog.ShowDialog() != true)
            {
                return;
            }

            try
            {
                PhotoImage.Source = Helper.LoadImageFromFile(dialog.FileName);
                chosenPhotoFile = dialog.FileName;
            }
            catch (Exception)
            {
                Helper.ShowError("Не удалось открыть выбранный файл. Выберите изображение в формате JPG или PNG.");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var db = Entities.GetContext();
            string errors = Validate(db);
            if (errors.Length > 0)
            {
                Helper.ShowError("Исправьте ошибки и повторите сохранение:\n\n" + errors);
                return;
            }

            bool isNew = product == null;
            string oldPhoto = isNew ? null : product.Photo;
            var target = isNew ? new Product() : product;

            target.Name = NameTextBox.Text.Trim();
            target.Article = ArticleTextBox.Text.Trim();
            target.Description = DescriptionTextBox.Text.Trim();
            target.Price = decimal.Parse(PriceTextBox.Text);
            target.Unit = UnitTextBox.Text.Trim();
            target.StockQuantity = int.Parse(StockTextBox.Text);
            target.Discount = int.Parse(DiscountTextBox.Text);
            target.CategoryId = ((Category)CategoryComboBox.SelectedItem).CategoryId;
            target.SupplierId = ((Supplier)SupplierComboBox.SelectedItem).SupplierId;
            target.ManufacturerId = GetManufacturer(db).ManufacturerId;

            try
            {
                if (chosenPhotoFile != null)
                {
                    target.Photo = Helper.SavePhoto(chosenPhotoFile);
                }
                if (isNew)
                {
                    db.Products.Add(target);
                }
                db.SaveChanges();

                // Старое фото удаляется только после успешного сохранения
                if (chosenPhotoFile != null && oldPhoto != null)
                {
                    Helper.DeletePhoto(oldPhoto);
                }
                Helper.ShowInfo("Товар успешно сохранён.");
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                if (isNew)
                {
                    db.Entry(target).State = System.Data.Entity.EntityState.Detached;
                }
                else
                {
                    db.Entry(target).Reload();
                }
                Helper.ShowError("Не удалось сохранить товар.\n\n" + ex.Message);
            }
        }

        // Производитель выбирается из списка или вводится вручную (тогда создаётся новый)
        private Manufacturer GetManufacturer(Entities db)
        {
            var selected = ManufacturerComboBox.SelectedItem as Manufacturer;
            if (selected != null)
            {
                return selected;
            }

            string name = ManufacturerComboBox.Text.Trim();
            var existing = db.Manufacturers.FirstOrDefault(m => m.Name == name);
            if (existing != null)
            {
                return existing;
            }

            var created = new Manufacturer { Name = name };
            db.Manufacturers.Add(created);
            db.SaveChanges();
            return created;
        }

        private string Validate(Entities db)
        {
            string errors = "";

            if (NameTextBox.Text.Trim().Length == 0)
            {
                errors += "- Введите наименование товара.\n";
            }

            string article = ArticleTextBox.Text.Trim();
            if (article.Length == 0)
            {
                errors += "- Введите артикул товара.\n";
            }
            else
            {
                int currentId = product == null ? 0 : product.ProductId;
                if (db.Products.Any(p => p.Article == article && p.ProductId != currentId))
                {
                    errors += "- Товар с таким артикулом уже существует. Укажите другой артикул.\n";
                }
            }

            if (CategoryComboBox.SelectedItem == null)
            {
                errors += "- Выберите категорию товара.\n";
            }
            if (SupplierComboBox.SelectedItem == null)
            {
                errors += "- Выберите поставщика.\n";
            }
            if (ManufacturerComboBox.SelectedItem == null && ManufacturerComboBox.Text.Trim().Length == 0)
            {
                errors += "- Укажите производителя.\n";
            }
            if (UnitTextBox.Text.Trim().Length == 0)
            {
                errors += "- Укажите единицу измерения.\n";
            }

            decimal price;
            if (!decimal.TryParse(PriceTextBox.Text, out price) || price < 0)
            {
                errors += "- Цена должна быть числом не меньше 0, например 15990,50.\n";
            }
            else if (decimal.Round(price, 2) != price || price > 9999999)
            {
                errors += "- Цена может содержать не более двух знаков после запятой и не превышать 9 999 999.\n";
            }

            int stock;
            if (!int.TryParse(StockTextBox.Text, out stock) || stock < 0)
            {
                errors += "- Количество на складе должно быть целым числом не меньше 0.\n";
            }

            int discount;
            if (!int.TryParse(DiscountTextBox.Text, out discount) || discount < 0 || discount > 100)
            {
                errors += "- Скидка должна быть целым числом от 0 до 100.\n";
            }

            return errors;
        }
    }
}
