using System;
using System.Collections.Generic;
using Common.Extensions;
using System.Linq;

namespace _05___HashSet_Collection
{
    internal class _03___HashSetWithLINQ
    {
        static void Main(string[] args)
        {
            // HashSet with LINQ Part 1
            HashSet<int> numbers = new HashSet<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            Console.WriteLine("Original HashSet: ");
            numbers.Print();


            var evenNumbers = numbers.Where(n => n % 2 == 0);
            Console.WriteLine("\nEven Numbers: ");
            evenNumbers.Print();

            var numbersGreaterThanFive = numbers.Where(n => n > 5);
            Console.WriteLine("\nNumbers greater than 5: ");
            numbersGreaterThanFive.Print();

            // HashSet with LINQ Part 2

            // Creating and populating a HashSet of strings
            HashSet<string> names = new HashSet<string> { "Alice", "Bob", "Charlie", "Daisy", "Ethan", "Fiona", "celine" };

            var namesStartingWithC = names.Where(name => name.StartsWith("C", StringComparison.OrdinalIgnoreCase));
            Console.WriteLine("\nNames starting with C: ");
            namesStartingWithC.Print();

            var namesLongerThanFour = names.Where(name => name.Length > 4);
            Console.WriteLine("\nNames longer than 4: ");
            namesLongerThanFour.Print();
        }
    }
}
