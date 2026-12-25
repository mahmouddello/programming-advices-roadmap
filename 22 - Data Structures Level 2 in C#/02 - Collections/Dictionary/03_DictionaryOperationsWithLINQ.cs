using System;
using System.Collections.Generic;
using System.Linq;

namespace _02___Collections.Dictionary
{
    internal class _03_DictionaryOperationsWithLINQ
    {
        static void Main()
        {
            Dictionary<string, int> fruitBasket = new Dictionary<string, int>
            {
                { "Apple", 5 },
                { "Banana", 2 },
                { "Orange", 7 }
            };

            // Select: transform
            var fruitInfo = fruitBasket.Select(kvp => new { kvp.Key, kvp.Value }); // Anonymous Type
            Console.WriteLine("Transformed Items:");
            foreach (var item in fruitInfo)
                Console.WriteLine($"Fruit: {item.Key}, Quantity: {item.Value}");

            // Where: filter
            var filteredFruit = fruitBasket.Where(kvp => kvp.Value > 3);
            Console.WriteLine("\nFiltered Items > 3:");
            foreach (var item in filteredFruit)
                Console.WriteLine($"Fruit: {item.Key}, Quantity: {item.Value}");

            // OrderBy: sort ascending by value
            var sortedByQuantity = fruitBasket.OrderBy(kvp => kvp.Value);
            Console.WriteLine("\nSorted Items:");
            foreach (var item in sortedByQuantity)
                Console.WriteLine($"Fruit: {item.Key}, Quantity: {item.Value}");

            // OrderByDescending: sort descending by value
            var sortedByQuantityDesc = fruitBasket.OrderByDescending(kvp => kvp.Value);
            Console.WriteLine("\nSorted Items Desc:");
            foreach (var item in sortedByQuantityDesc)
                Console.WriteLine($"Fruit: {item.Key}, Quantity: {item.Value}");

            // Sum: aggregate
            int totalQuantity = fruitBasket.Sum(kvp => kvp.Value);
            Console.WriteLine($"\nTotal Quantity: {totalQuantity}");

            // Or
            totalQuantity = fruitBasket.Values.Sum();
            Console.WriteLine($"Total Quantity: {totalQuantity}");

            // Max and Min
            int min = fruitBasket.Values.Min();
            int max = fruitBasket.Values.Max();

            Console.WriteLine($"Min: {min}, Max: {max}");

            Console.ReadKey();
        }
    }
}
