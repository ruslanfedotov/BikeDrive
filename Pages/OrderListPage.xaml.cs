using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BikeDrive.Pages
{
    public partial class OrderListPage : Page
    {
        public OrderListPage()
        {
            InitializeComponent();
            Tag = Helper.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            AddButton.Visibility = Helper.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            IsVisibleChanged += Page_IsVisibleChanged;
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (IsVisible)
            {
                LoadOrders();
            }
        }

        private void LoadOrders()
        {
            try
            {
                OrderListView.ItemsSource = Entities.GetContext().Orders
                    .Include(o => o.OrderStatus)
                    .Include(o => o.PickupPoint)
                    .Include(o => o.Items.Select(i => i.Product))
                    .OrderBy(o => o.OrderId)
                    .ToList();
            }
            catch (Exception ex)
            {
                Helper.ShowError("Не удалось загрузить список заказов.\n\n" + ex.Message);
            }
        }

        // Редактировать заказы может только администратор
        private void OrderListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var order = OrderListView.SelectedItem as Order;
            if (order == null)
            {
                return;
            }
            OrderListView.SelectedItem = null;
            if (Helper.IsAdmin)
            {
                NavigationService.Navigate(new OrderEditPage(order));
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrderEditPage(null));
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var order = (sender as Button).DataContext as Order;
            if (!Helper.Confirm("Удалить заказ №" + order.OrderId + "? Это действие нельзя отменить."))
            {
                return;
            }

            var db = Entities.GetContext();
            try
            {
                // Состав заказа удаляется вместе с заказом (каскад в БД)
                db.OrderItems.RemoveRange(order.Items.ToList());
                db.Orders.Remove(order);
                db.SaveChanges();
                LoadOrders();
            }
            catch (Exception ex)
            {
                Helper.ShowError("Не удалось удалить заказ.\n\n" + ex.Message);
                LoadOrders();
            }
        }
    }
}
