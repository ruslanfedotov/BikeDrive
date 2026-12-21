using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace BikeDrive
{
    [Table("Role")]
    public class Role
    {
        public int RoleId { get; set; }
        public string Name { get; set; }
    }

    [Table("User")]
    public class User
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public string FullName { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public virtual Role Role { get; set; }
    }

    [Table("Category")]
    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
    }

    [Table("Manufacturer")]
    public class Manufacturer
    {
        public int ManufacturerId { get; set; }
        public string Name { get; set; }
    }

    [Table("Supplier")]
    public class Supplier
    {
        public int SupplierId { get; set; }
        public string Name { get; set; }
    }

    [Table("PickupPoint")]
    public class PickupPoint
    {
        public int PickupPointId { get; set; }
        public string Address { get; set; }
    }

    [Table("OrderStatus")]
    public class OrderStatus
    {
        public int OrderStatusId { get; set; }
        public string Name { get; set; }
    }

    [Table("Product")]
    public class Product
    {
        public int ProductId { get; set; }
        public string Article { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public decimal Price { get; set; }
        public int SupplierId { get; set; }
        public int ManufacturerId { get; set; }
        public int CategoryId { get; set; }
        public int Discount { get; set; }
        public int StockQuantity { get; set; }
        public string Description { get; set; }
        public string Photo { get; set; }
        public virtual Supplier Supplier { get; set; }
        public virtual Manufacturer Manufacturer { get; set; }
        public virtual Category Category { get; set; }

        // Свойства ниже нужны только для вывода списка и в БД не хранятся
        [NotMapped]
        public decimal FinalPrice
        {
            get { return Math.Round(Price * (100 - Discount) / 100m, 2); }
        }

        [NotMapped]
        public bool HasDiscount
        {
            get { return Discount > 0; }
        }

        [NotMapped]
        public Brush RowBackground
        {
            get
            {
                // Отсутствие на складе важнее размера скидки
                if (StockQuantity == 0)
                {
                    return Brushes.LightGray;
                }
                if (Discount > 15)
                {
                    return new SolidColorBrush(Color.FromRgb(0x48, 0x3D, 0x8B));
                }
                return Brushes.White;
            }
        }

        [NotMapped]
        public Brush TextColor
        {
            get
            {
                bool darkRow = StockQuantity > 0 && Discount > 15;
                return darkRow ? Brushes.White : Brushes.Black;
            }
        }

        [NotMapped]
        public ImageSource Image
        {
            get { return Helper.LoadImage(Photo); }
        }
    }

    [Table("Order")]
    public class Order
    {
        public Order()
        {
            Items = new List<OrderItem>();
        }

        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public int PickupPointId { get; set; }
        public int UserId { get; set; }
        public int ReceiveCode { get; set; }
        public int OrderStatusId { get; set; }
        public virtual PickupPoint PickupPoint { get; set; }
        public virtual User User { get; set; }
        public virtual OrderStatus OrderStatus { get; set; }
        public virtual ICollection<OrderItem> Items { get; set; }

        // Артикулы заказа в формате "артикул, количество, артикул, количество"
        [NotMapped]
        public string ArticleText
        {
            get
            {
                var parts = new List<string>();
                if (Items != null)
                {
                    foreach (var item in Items)
                    {
                        parts.Add(item.Product.Article);
                        parts.Add(item.Quantity.ToString());
                    }
                }
                return string.Join(", ", parts);
            }
        }
    }

    [Table("OrderItem")]
    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public virtual Product Product { get; set; }
    }

    // Контекст базы данных
    public class Entities : DbContext
    {
        private static Entities context;

        static Entities()
        {
            Database.SetInitializer<Entities>(null);
        }

        public Entities() : base("name=Entities")
        {
        }

        // Одно общее подключение на всё приложение
        public static Entities GetContext()
        {
            if (context == null)
            {
                context = new Entities();
            }
            return context;
        }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Manufacturer> Manufacturers { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<PickupPoint> PickupPoints { get; set; }
        public DbSet<OrderStatus> OrderStatuses { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
    }
}
