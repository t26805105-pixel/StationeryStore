namespace StationeryStore.Algorithms
{
    public static class InventoryManager
    {
        public static decimal CalculateInventoryValue(Dictionary<string, (int quantity, decimal price)> products)
        {
            decimal totalValue = 0;
            foreach (var product in products.Values)
            {
                totalValue += product.quantity * product.price;
            }
            return totalValue;
        }
        
        public static List<string> FindLowStockProducts(Dictionary<string, (int quantity, int minLevel)> products)
        {
            var lowStock = new List<string>();
            foreach (var product in products)
            {
                if (product.Value.quantity < product.Value.minLevel)
                {
                    lowStock.Add(product.Key);
                }
            }
            return lowStock;
        }
        
        public static void Demonstrate()
        {
            Console.WriteLine("=== МЕНЕДЖЕР ІНВЕНТАРЮ ===");
            
            var products = new Dictionary<string, (int quantity, decimal price)>
            {
                { "Ручки", (100, 15.50m) },
                { "Олівці", (200, 8.75m) },
                { "Зошити", (150, 25.30m) }
            };
            
            decimal totalValue = CalculateInventoryValue(products);
            Console.WriteLine($"Загальна вартість інвентаря: {totalValue} грн");
            
            var stockLevels = new Dictionary<string, (int quantity, int minLevel)>
            {
                { "Ручки", (5, 50) },
                { "Олівці", (80, 100) },
                { "Зошити", (10, 30) }
            };
            
            var lowStock = FindLowStockProducts(stockLevels);
            Console.WriteLine($"Товари, які закінчуються: {string.Join(", ", lowStock)}");
        }
    }
}