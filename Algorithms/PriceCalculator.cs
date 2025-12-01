namespace StationeryStore.Algorithms
{
    public static class PriceCalculator
    {
        public static decimal CalculateDiscount(decimal originalPrice, int discountPercent)
        {
            return originalPrice * discountPercent / 100;
        }
        
        public static decimal CalculateFinalPrice(decimal originalPrice, int discountPercent)
        {
            decimal discount = CalculateDiscount(originalPrice, discountPercent);
            return originalPrice - discount;
        }
        
        public static void Demonstrate()
        {
            Console.WriteLine("=== КАЛЬКУЛЯТОР ЦІН ===");
            
            decimal notebookPrice = 45.50m;
            int discount = 15;
            
            decimal discountAmount = CalculateDiscount(notebookPrice, discount);
            decimal finalPrice = CalculateFinalPrice(notebookPrice, discount);
            
            Console.WriteLine($"Зошит: {notebookPrice} грн");
            Console.WriteLine($"Знижка {discount}%: {discountAmount} грн");
            Console.WriteLine($"Фінальна ціна: {finalPrice} грн");
        }
    }
}