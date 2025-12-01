namespace StationeryStore.Algorithms
{
    public static class ProductCalculator
    {
        public static decimal CalculateTotalPrice(int quantity, decimal price)
        {
            return quantity * price;
        }
        
        public static int CalculateRestockQuantity(int currentStock, int minStockLevel)
        {
            return Math.Max(0, minStockLevel - currentStock);
        }
        
        public static void Demonstrate()
        {
            Console.WriteLine("=== КАЛЬКУЛЯТОР ТОВАРІВ ===");
            
            int pensQuantity = 50;
            decimal penPrice = 15.75m;
            decimal total = CalculateTotalPrice(pensQuantity, penPrice);
            Console.WriteLine($"50 ручок по {penPrice} грн = {total} грн");
            
            int currentPencils = 10;
            int minPencils = 100;
            int restock = CalculateRestockQuantity(currentPencils, minPencils);
            Console.WriteLine($"Потрібно докупити олівців: {restock} шт.");
        }
    }
}