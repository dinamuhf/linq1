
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

            #region 2
            Console.WriteLine("1) First Product Out of Stock:");
            var firstOutOfStock = ListGenerators.ProductList
                .FirstOrDefault(p => p.UnitsInStock == 0);
            Console.WriteLine(firstOutOfStock);
            Console.WriteLine(new string('-', 50));

            Console.WriteLine("2) First Product with Price > 1000:");
            var expensiveProduct = ListGenerators.ProductList
                .FirstOrDefault(p => p.UnitPrice > 1000);
            Console.WriteLine(expensiveProduct != null ? expensiveProduct.ToString() : "No product found");
            Console.WriteLine(new string('-', 50));

            Console.WriteLine("3) Second number > 5:");
            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var secondNumberGreaterThan5 = numbers
                .Where(n => n > 5)
                .Skip(1)
                .FirstOrDefault();
            Console.WriteLine(secondNumberGreaterThan5);
            #endregion
        }
    }
}