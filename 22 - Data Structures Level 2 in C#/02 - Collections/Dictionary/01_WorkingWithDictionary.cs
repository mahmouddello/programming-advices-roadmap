using System;
using System.Collections.Generic;

namespace _02___Collections.Dictionary
{
    internal class _01_WorkingWithDictionary
    {
        static void Main(string[] args)
        {
            // Create and Initalize
            Dictionary<string, int> fruitBasket = new Dictionary<string, int>();

            // Shortcut, and fill it at creation
            var fruitBasket2 = new Dictionary<string, int>
            {
                ["Apple"] = 5,
                ["Banana"] = 2
            };

            // Adding Elements
            fruitBasket.Add("Apple", 5);
            fruitBasket.Add("Banana", 2);
            fruitBasket.Add("Orange", 12);

            // fruitBasket.Add("Banana", 8); // Run-Time Error

            // Accessing Data
            int appleQuantity = fruitBasket["Apple"]; // If key doesn't exist, throws KeyNotFoundException
            Console.WriteLine("Apple Quantity: " + appleQuantity);

            if (fruitBasket.TryGetValue("Mango", out int qty)) // Safer way to access the data
                Console.WriteLine(qty);

            // Updating
            // Indexer Setter adds the pair if the key doesn't exist, or overwrites the existing one.
            // A type in the key name will create a new key-value pair inside the dectionary.
            fruitBasket["Apple"] = 10;

            // Removing
            bool result = fruitBasket.Remove("Banana"); // true, or false. If key doesn't exist there's no exception

            Console.WriteLine("\nDictionary Content after removing Banana:");
            foreach (KeyValuePair<string, int> item in fruitBasket)
                Console.WriteLine($"Fruit: {item.Key}, Quantity: {item.Value}");
        }
    }
}
