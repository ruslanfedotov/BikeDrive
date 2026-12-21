using System.Collections.Generic;
using System.Linq;

namespace BikeDrive
{
    // Корзина текущего клиента: хранится в памяти, пока клиент не вышел из системы
    public static class Cart
    {
        // Ключ - ProductId, значение - количество
        private static readonly Dictionary<int, int> Items = new Dictionary<int, int>();

        public static int TotalQuantity
        {
            get { return Items.Values.Sum(); }
        }

        public static bool IsEmpty
        {
            get { return Items.Count == 0; }
        }

        public static int GetQuantity(int productId)
        {
            int quantity;
            return Items.TryGetValue(productId, out quantity) ? quantity : 0;
        }

        public static void SetQuantity(int productId, int quantity)
        {
            if (quantity <= 0)
            {
                Items.Remove(productId);
                return;
            }
            Items[productId] = quantity;
        }

        public static void Remove(int productId)
        {
            Items.Remove(productId);
        }

        public static void Clear()
        {
            Items.Clear();
        }

        public static List<int> ProductIds
        {
            get { return Items.Keys.ToList(); }
        }
    }

    // Строка корзины для вывода на странице
    public class CartLine
    {
        public Product Product { get; set; }
        public int Quantity { get; set; }

        public decimal Sum
        {
            get { return Product.FinalPrice * Quantity; }
        }
    }
}
