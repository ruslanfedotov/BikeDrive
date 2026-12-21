using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BikeDrive.Pages
{
    public partial class ProductListPage : Page
    {
        private List<Product> allProducts = new List<Product>();

        public ProductListPage()
        {
            InitializeComponent();

            // Видимость кнопки удаления в карточках берётся из Tag страницы
            Tag = Helper.IsAdmin ? Visibility.Visible : Visibility.Collapsed;

            ToolPanel.Visibility = Helper.IsStaff ? Visibility.Visible : Visibility.Collapsed;
            AddButton.Visibility = Helper.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            Loaded += Page_Loaded;
        }

        // Список загружается при каждом показе страницы, в том числе при возврате назад
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateCartButton();
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                allProducts = Entities.GetContext().Products
                    .Include(p => p.Category)
                    .Include(p => p.Manufacturer)
                    .Include(p => p.Supplier)
                    .ToList();
            }
            catch (Exception ex)
            {
                string message = "Не удалось загрузить список товаров из базы данных.\n\n" + Helper.GetFullMessage(ex);
                Dispatcher.BeginInvoke(new Action(() => Helper.ShowError(message)));
                return;
            }
            UpdateList();
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            UpdateList();
        }

        // Поиск, фильтр и сортировка применяются вместе при каждом изменении
        private void UpdateList()
        {
            if (!IsInitialized)
            {
                return;
            }

            IEnumerable<Product> products = allProducts;

            if (Helper.IsStaff)
            {
                products = Search(products, SearchTextBox.Text.Trim());
                products = FilterByDiscount(products, DiscountComboBox.SelectedIndex);
                products = Sort(products, SortComboBox.SelectedIndex);
            }

            var result = products.ToList();
            ProductListView.ItemsSource = result;
        }

        private IEnumerable<Product> Search(IEnumerable<Product> products, string text)
        {
            if (text.Length == 0)
            {
                return products;
            }
            string lower = text.ToLower();
            return products.Where(p => Contains(p.Article, lower)
                || Contains(p.Name, lower)
                || Contains(p.Description, lower)
                || Contains(p.Unit, lower)
                || Contains(p.Category.Name, lower)
                || Contains(p.Manufacturer.Name, lower)
                || Contains(p.Supplier.Name, lower));
        }

        private bool Contains(string value, string lowerText)
        {
            return value != null && value.ToLower().Contains(lowerText);
        }

        private IEnumerable<Product> FilterByDiscount(IEnumerable<Product> products, int range)
        {
            switch (range)
            {
                case 1:
                    return products.Where(p => p.Discount < 12);
                case 2:
                    return products.Where(p => p.Discount >= 12 && p.Discount < 19);
                case 3:
                    return products.Where(p => p.Discount >= 19);
                default:
                    return products;
            }
        }

        private IEnumerable<Product> Sort(IEnumerable<Product> products, int sortIndex)
        {
            switch (sortIndex)
            {
                case 1:
                    return products.OrderBy(p => p.StockQuantity);
                case 2:
                    return products.OrderByDescending(p => p.StockQuantity);
                case 3:
                    return products.OrderBy(p => p.Price);
                case 4:
                    return products.OrderByDescending(p => p.Price);
                case 5:
                    return products.OrderBy(p => p.Discount);
                case 6:
                    return products.OrderByDescending(p => p.Discount);
                default:
                    return products;
            }
        }

        // Администратор открывает форму редактирования нажатием на товар
        private void ProductListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var product = ProductListView.SelectedItem as Product;
            if (product == null)
            {
                return;
            }
            ProductListView.SelectedItem = null;
            if (Helper.IsAdmin)
            {
                NavigationService.Navigate(new ProductEditPage(product));
            }
        }

        private void UpdateCartButton()
        {
            CartButton.Content = "Корзина (" + Cart.TotalQuantity + ")";
        }

        private void CartButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CartPage());
        }

        private void AddToCartButton_Click(object sender, RoutedEventArgs e)
        {
            var product = (sender as Button).DataContext as Product;
            int inCart = Cart.GetQuantity(product.ProductId);

            if (product.StockQuantity == 0)
            {
                Helper.ShowWarning("Товара «" + product.Name + "» нет на складе, добавить его в корзину нельзя.");
                return;
            }
            if (inCart + 1 > product.StockQuantity)
            {
                Helper.ShowWarning("На складе всего " + product.StockQuantity + " шт. товара «" + product.Name
                    + "», все они уже в вашей корзине.");
                return;
            }

            Cart.SetQuantity(product.ProductId, inCart + 1);
            UpdateCartButton();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProductEditPage(null));
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrderListPage());
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var product = (sender as Button).DataContext as Product;
            var db = Entities.GetContext();

            // Товар из заказа удалять нельзя
            if (db.OrderItems.Any(i => i.ProductId == product.ProductId))
            {
                Helper.ShowWarning("Товар «" + product.Name + "» присутствует в заказах, поэтому его нельзя удалить.");
                return;
            }

            if (!Helper.Confirm("Удалить товар «" + product.Name + "»? Это действие нельзя отменить."))
            {
                return;
            }

            try
            {
                db.Products.Remove(product);
                db.SaveChanges();
                LoadProducts();
            }
            catch (Exception ex)
            {
                db.Entry(product).State = EntityState.Unchanged;
                Helper.ShowError("Не удалось удалить товар.\n\n" + ex.Message);
            }
        }
    }
}
