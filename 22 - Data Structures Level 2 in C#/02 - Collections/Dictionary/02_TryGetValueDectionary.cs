using System;
using System.Collections.Generic;

namespace _02___Collections.Dictionary
{
    internal class _02_TryGetValueDectionary
    {
        static void Main(string[] args)
        {
            var fruitBasket = new Dictionary<string, int>
            {
                { "Apple", 5 },
                { "Banana", 2 }
            };

            if (fruitBasket.TryGetValue("Apple", out int appleQuantity))
                Console.WriteLine($"Apple quantity: {appleQuantity}");
            else
                Console.WriteLine("Apple not found in the basket.");

            // Produces Exception
            Console.WriteLine(fruitBasket["Mango"]);

            if (fruitBasket.TryGetValue("Mango", out int qty))
                Console.WriteLine("Found, Value is: " + qty); // qty = 0, but that tells you nothing. Always check the returned bool, not the value

        }
    }
}
