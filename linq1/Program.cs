
using System;
using System.Linq;

namespace ASSLINQ
{
    class Program
    {
        static void Main(string[] args)
        {

            #region 1
            Console.WriteLine("1) Products Out of Stock:");
            var outOfStockProducts = ListGenerators.ProductList
                .Where(p => p.UnitsInStock == 0)
                .ToList();
            foreach (var product in outOfStockProducts)
                Console.WriteLine(product);
            Console.WriteLine(new string('-', 50));

            Console.WriteLine("2) Products In Stock & Price > 3.00:");
            var inStockExpensiveProducts = ListGenerators.ProductList
                .Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00M)
                .ToList();
            foreach (var product in inStockExpensiveProducts)
                Console.WriteLine(product);
            Console.WriteLine(new string('-', 50));

            Console.WriteLine("3) Digits whose name length < value:");
            string[] ArrStrings = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var shortNameDigits = ArrStrings
                .Select((name, index) => new { Name = name, Value = index })
                .Where(x => x.Name.Length < x.Value)
                .ToList();
            foreach (var digit in shortNameDigits)
                Console.WriteLine($"Value: {digit.Value}, Name: {digit.Name}");
            Console.WriteLine(new string('-', 50));
            #endregion
        }
    }
}