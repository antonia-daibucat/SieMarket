namespace SieMarket.Models
{
    public class Item
    {
        public string productName {  get; set; }
        public int quantity {  get; set; }
        public decimal price { get; set; }
        public Item(string product_Name, int p_quantity, decimal p_price)
        {
            productName=product_Name;
            quantity = p_quantity;
            price=p_price;
        }
    }
}
