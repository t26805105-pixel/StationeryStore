using StationeryStore.Algorithms;

namespace StationeryStore
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ІНТЕРНЕТ-МАГАЗИН КАНЦЕЛЯРІЇ ===");
            Console.WriteLine("Демонстрація алгоритмів\n");

            ProductCalculator.Demonstrate();
            Console.WriteLine();

            PriceCalculator.Demonstrate();
            Console.WriteLine();

            InventoryManager.Demonstrate();

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}   