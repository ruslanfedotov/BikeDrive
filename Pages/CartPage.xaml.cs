using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BikeDrive.Pages
{
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();
            Loaded += Page_Loaded;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                var db = Entities.GetContext();
                PickupPointComboBox.ItemsSource = db.PickupPoints.OrderBy(p => p.Address).ToList();
                PickupPointComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                string message = "Не удалось загрузить пункты выдачи.\n\n" + Helper.GetFullMessage(ex);
                Dispatcher.BeginInvoke(new Action(() => Helper.ShowError(message)));
            }
            UpdateCart();
        }

        // Перечитывает корзину и пересчитывает итог
        private void UpdateCart()
        {
            var db = Entities.GetContext();
            var lines = new List<CartLine>();

            foreach (int productId in Cart.ProductIds)
            {
                var product = db.Products.FirstOrDefault(p => p.ProductId == productId);
                if (product == null)
                {
                    // Товар удалён из базы - убираем его из корзины
                    Cart.Remove(productId);
                    continue;
                }
                lines.Add(new CartLine { Product = product, Quantity = Cart.GetQuantity(productId) });
            }

            CartListView.ItemsSource = lines;
            TotalText.Text = "Итого: " + lines.Sum(l => l.Sum).ToString("N2") + " руб.";
            EmptyText.Visibility = lines.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            OrderButton.IsEnabled = lines.Count > 0;
        }

        private void PlusButton_Click(object sender, RoutedEventArgs e)
        {
            var line = (sender as Button).DataContext as CartLine;
            if (line.Quantity + 1 > line.Product.StockQuantity)
            {
                Helper.ShowWarning("На складе всего " + line.Product.StockQuantity + " шт. товара «"
                    + line.Product.Name + "», больше добавить нельзя.");
                return;
            }
            Cart.SetQuantity(line.Product.ProductId, line.Quantity + 1);
            UpdateCart();
        }

        private void MinusButton_Click(object sender, RoutedEventArgs e)
        {
            var line = (sender as Button).DataContext as CartLine;
            Cart.SetQuantity(line.Product.ProductId, line.Quantity - 1);
            UpdateCart();
        }

        private void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            var line = (sender as Button).DataContext as CartLine;
            Cart.Remove(line.Product.ProductId);
            UpdateCart();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            if (Cart.IsEmpty)
            {
                return;
            }
            if (Helper.Confirm("Убрать из корзины все товары?"))
            {
                Cart.Clear();
                UpdateCart();
            }
        }

        private void OrderButton_Click(object sender, RoutedEventArgs e)
        {
            // Заказ оформляется на учётную запись, поэтому гостю нужно войти или зарегистрироваться.
            // Корзина при этом сохраняется.
            if (Helper.CurrentUser == null)
            {
                if (Helper.Confirm("Чтобы оформить заказ, нужно войти в систему или зарегистрироваться. "
                    + "Корзина сохранится. Перейти к окну входа?"))
                {
                    NavigationService.Navigate(new LoginPage());
                }
                return;
            }

            if (PickupPointComboBox.SelectedItem == null)
            {
                Helper.ShowError("Выберите пункт выдачи заказа.");
                return;
            }

            var db = Entities.GetContext();
            var lines = (List<CartLine>)CartListView.ItemsSource;

            // Остатки проверяются повторно: за время работы они могли измениться
            foreach (var line in lines)
            {
                db.Entry(line.Product).Reload();
                if (line.Quantity > line.Product.StockQuantity)
                {
                    Helper.ShowError("Товара «" + line.Product.Name + "» на складе осталось "
                        + line.Product.StockQuantity + " шт., а в корзине " + line.Quantity
                        + ". Уменьшите количество и повторите оформление.");
                    UpdateCart();
                    return;
                }
            }

            if (!Helper.Confirm("Оформить заказ на сумму " + lines.Sum(l => l.Sum).ToString("N2") + " руб.?"))
            {
                return;
            }

            try
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    int lastCode = db.Orders.Any() ? db.Orders.Max(o => o.ReceiveCode) : 900;
                    var order = new Order
                    {
                        OrderDate = DateTime.Today,
                        DeliveryDate = DateTime.Today.AddDays(7),
                        PickupPointId = ((PickupPoint)PickupPointComboBox.SelectedItem).PickupPointId,
                        UserId = Helper.CurrentUser.UserId,
                        ReceiveCode = lastCode + 1,
                        OrderStatusId = db.OrderStatuses.First(s => s.Name == "Новый").OrderStatusId
                    };
                    db.Orders.Add(order);
                    db.SaveChanges();

                    foreach (var line in lines)
                    {
                        db.OrderItems.Add(new OrderItem
                        {
                            OrderId = order.OrderId,
                            ProductId = line.Product.ProductId,
                            Quantity = line.Quantity
                        });
                        line.Product.StockQuantity -= line.Quantity;
                    }
                    db.SaveChanges();
                    transaction.Commit();

                    Cart.Clear();
                    Helper.ShowInfo("Заказ №" + order.OrderId + " оформлен.\nКод для получения: " + order.ReceiveCode
                        + "\nДата выдачи: " + order.DeliveryDate.ToString("dd.MM.yyyy"));
                }
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                Helper.ShowError("Не удалось оформить заказ.\n\n" + Helper.GetFullMessage(ex));
            }
        }
    }
}
