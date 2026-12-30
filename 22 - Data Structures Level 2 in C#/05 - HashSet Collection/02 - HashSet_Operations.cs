using System;
using System.Collections.Generic;
using System.Linq;
using Common.Extensions;

namespace _05___HashSet_Collection
{
    internal class _02___HashSet_Operations
    {
        static void Main(string[] args)
        {
            HashSet<string> fruits = new HashSet<string> { "Apple", "Orange", "Banana" };

            // 1. Checking for existence of an item
            if (fruits.Contains("Apple"))
                Console.WriteLine("Apple is in the HashSet");
            else
                Console.WriteLine("Apple isn't in the HashSet");

            if (fruits.Contains("Strawberry"))
                Console.WriteLine("Strawberry is in the HashSet");
            else
                Console.WriteLine("Strawberry isn't in the HashSet");

            // 2. Remove Items from HashSet
            Console.WriteLine("\nHashSet Item Count = " + fruits.Count.ToString());

            // Remove Banana from the HashSet
            fruits.Remove("Banana");
            Console.WriteLine("HashSet Item Count after removing Banana = " + fruits.Count.ToString());

            // Removing not existing item return false, doesn't throw
            fruits.Remove("Strawberry");
            Console.WriteLine("HashSet Item Count after removing Strawberry (doesn't exist) = " + fruits.Count.ToString());

            fruits.Print();

            fruits.RemoveWhere(f => f.Length >= 6); // Remove every fruit which it's length 6 or more
            fruits.Print();

            // Remove all elements
            fruits.Clear();
            Console.WriteLine($"\nHashSet Item count after .Clear() = {fruits.Count}");

            // To release the memory, use TrimExcess()
            fruits.TrimExcess();

            // 3. Remove duplicates with HashSet
            int[] array = new int[] { 1, 2, 2, 3, 4, 5, 6, 3, 4, 8, 1, 9 };

            Console.WriteLine($"\n array after removing duplicates:\n");
            HashSet<int> uniqueNumbers = new HashSet<int>(array);
            uniqueNumbers.Print();

            // or
            int[] uniqueArray = array.Distinct().ToArray();
            Console.WriteLine(string.Join(", ", uniqueArray));
        }
    }
}
