using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SieMarket.Models;

namespace SieMarket.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }
        public string TopSpender { get; set; } = "";
        public Dictionary<string, int> PopularProducts { get; set; } = new();
        public void OnGet()
        {
            // Date de test
            var o1 = new Order(1, "Antonia");
            o1.orderedItems.Add(new Item("Laptop", 1, 1200m));

            var o2 = new Order(2, "Andrei");
            o2.orderedItems.Add(new Item("Mouse", 2, 50m));

            var list = new List<Order> { o1, o2 };

  
            TopSpender = Order.GetTopSpender(list);
            PopularProducts = Order.GetPopularProducts(list);

        }
    }
}
