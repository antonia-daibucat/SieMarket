using System.Text.RegularExpressions;

namespace SieMarket.Models
{
    public class Order
    {
        public int orderId { get; set; }
        public string customerName {  get; set; }
        public List<Item> orderedItems { get; set; }= new List<Item>();
        public Order(int order_Id, string customer_Name)
        {
            orderId = order_Id;
            customerName = customer_Name;
        }
        public decimal CalculateFinalPrice()
        {
            decimal total = orderedItems.Sum(item => item.price * item.quantity);
            if (total > 500)
            {
                total *= 0.9m;
            }
            return total;
        }

        public static string GetTopSpender(List<Order> allOrders)
        {
            if (allOrders == null)
                return "No orders found!";

            return allOrders.GroupBy(o => o.customerName).Select(group => new
            {
                name = group.Key,
                totalSpend = group.Sum(o => o.CalculateFinalPrice())
            }).OrderByDescending(c => c.totalSpend)
              .FirstOrDefault()?.name;

        }

        public static Dictionary<string, int> GetPopularProducts(List<Order> allOrders)
        {
            if (allOrders == null)
                return new Dictionary<string, int>();
            return allOrders
                .SelectMany(o => o.orderedItems)
                .GroupBy(item => item.productName)
                .ToDictionary(
                group => group.Key,
                group => group.Sum(Item => Item.quantity)
                );
        }


    }
}
