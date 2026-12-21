using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BikeDrive.Pages
{
    public partial class OrderEditPage : Page
    {
        private Order order;

        // order = null означает добавление нового заказа
        public OrderEditPage(Order order)
        {
            InitializeComponent();
            this.order = order;

            var db = Entities.GetContext();
            var statuses = db.OrderStatuses.OrderBy(s => s.OrderStatusId).ToList();
            var points = db.PickupPoints.OrderBy(p => p.Address).ToList();
            var users = db.Users.OrderBy(u => u.FullName).ToList();
            StatusComboBox.ItemsSource = statuses;
            PickupPointComboBox.ItemsSource = points;
            UserComboBox.ItemsSource = users;

            if (order == null)
            {
                Title = "Добавление заказа";
                IdPanel.Visibility = Visibility.Collapsed;
                StatusComboBox.SelectedItem = statuses.First();
                OrderDatePicker.SelectedDate = DateTime.Today;
                DeliveryDatePicker.SelectedDate = DateTime.Today.AddDays(7);
                int maxCode = db.Orders.Any() ? db.Orders.Max(o => o.ReceiveCode) : 900;
                CodeTextBox.Text = (maxCode + 1).ToString();
                return;
            }

            Title = "Редактирование заказа";
            IdTextBox.Text = order.OrderId.ToString();
            ArticleTextBox.Text = order.ArticleText;
            StatusComboBox.SelectedItem = statuses.First(s => s.OrderStatusId == order.OrderStatusId);
            PickupPointComboBox.SelectedItem = points.First(p => p.PickupPointId == order.PickupPointId);
            UserComboBox.SelectedItem = users.First(u => u.UserId == order.UserId);
            OrderDatePicker.SelectedDate = order.OrderDate;
            DeliveryDatePicker.SelectedDate = order.DeliveryDate;
            CodeTextBox.Text = order.ReceiveCode.ToString();
        }

        private void Digits_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9]+$");
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var db = Entities.GetContext();
            string errors = "";

            // Разбор строки "артикул, количество, артикул, количество"
            var items = ParseItems(db, ref errors);

            if (StatusComboBox.SelectedItem == null)
            {
                errors += "- Выберите статус заказа.\n";
            }
            if (PickupPointComboBox.SelectedItem == null)
            {
                errors += "- Выберите адрес пункта выдачи.\n";
            }
            if (UserComboBox.SelectedItem == null)
            {
                errors += "- Выберите клиента.\n";
            }
            if (OrderDatePicker.SelectedDate == null || DeliveryDatePicker.SelectedDate == null)
            {
                errors += "- Укажите дату заказа и дату выдачи.\n";
            }
            else if (DeliveryDatePicker.SelectedDate < OrderDatePicker.SelectedDate)
            {
                errors += "- Дата выдачи не может быть раньше даты заказа.\n";
            }

            int code;
            if (!int.TryParse(CodeTextBox.Text, out code) || code < 100)
            {
                errors += "- Код для получения должен быть числом не меньше 100.\n";
            }

            if (errors.Length > 0)
            {
                Helper.ShowError("Исправьте ошибки и повторите сохранение:\n\n" + errors);
                return;
            }

            bool isNew = order == null;
            var target = isNew ? new Order() : order;
            target.OrderStatusId = ((OrderStatus)StatusComboBox.SelectedItem).OrderStatusId;
            target.PickupPointId = ((PickupPoint)PickupPointComboBox.SelectedItem).PickupPointId;
            target.UserId = ((User)UserComboBox.SelectedItem).UserId;
            target.OrderDate = OrderDatePicker.SelectedDate.Value;
            target.DeliveryDate = DeliveryDatePicker.SelectedDate.Value;
            target.ReceiveCode = code;

            try
            {
                // Старый состав удаляется и записывается новый в одной транзакции
                using (var transaction = db.Database.BeginTransaction())
                {
                    if (isNew)
                    {
                        db.Orders.Add(target);
                    }
                    else
                    {
                        db.OrderItems.RemoveRange(target.Items.ToList());
                    }
                    db.SaveChanges();

                    foreach (var item in items)
                    {
                        item.OrderId = target.OrderId;
                        db.OrderItems.Add(item);
                    }
                    db.SaveChanges();
                    transaction.Commit();
                }
                Helper.ShowInfo("Заказ успешно сохранён.");
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                if (isNew)
                {
                    db.Entry(target).State = System.Data.Entity.EntityState.Detached;
                }
                Helper.ShowError("Не удалось сохранить заказ.\n\n" + ex.Message);
            }
        }

        private List<OrderItem> ParseItems(Entities db, ref string errors)
        {
            var result = new List<OrderItem>();
            var parts = ArticleTextBox.Text.Split(',').Select(p => p.Trim()).ToList();

            if (ArticleTextBox.Text.Trim().Length == 0)
            {
                errors += "- Введите артикулы заказа.\n";
                return result;
            }
            if (parts.Count % 2 != 0)
            {
                errors += "- Артикулы вводятся парами: артикул, количество (например: G843H5, 2).\n";
                return result;
            }

            for (int i = 0; i < parts.Count; i += 2)
            {
                string article = parts[i];
                int quantity;
                var product = db.Products.FirstOrDefault(p => p.Article == article);
                if (product == null)
                {
                    errors += "- Товар с артикулом «" + article + "» не найден.\n";
                    continue;
                }
                if (!int.TryParse(parts[i + 1], out quantity) || quantity <= 0)
                {
                    errors += "- Количество для артикула «" + article + "» должно быть целым числом больше 0.\n";
                    continue;
                }

                // Повторяющиеся артикулы объединяются
                var existing = result.FirstOrDefault(r => r.ProductId == product.ProductId);
                if (existing != null)
                {
                    existing.Quantity += quantity;
                }
                else
                {
                    result.Add(new OrderItem { ProductId = product.ProductId, Quantity = quantity });
                }
            }
            return result;
        }
    }
}
