using System;
using System.Collections.Generic;
using System.Linq;

namespace _02___Collections.List_in_C_
{
    internal class _08___SortingListMethods
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { -8, 4, 16, -320, 440, 666, 55, 91, 22};

            // Default Sorting
            numbers.Sort();
            Console.WriteLine("Default Sorting (Ascending): [" + string.Join(", ", numbers) + "]");

            // Descending Order
            numbers.Reverse();
            Console.WriteLine("Reverse (Descending Sorting): [" + string.Join(", ", numbers) + "]");

            // Sorting with LINQ
            Console.WriteLine();
            var sortedAscending = numbers.OrderBy(x => x);
            Console.WriteLine("Ascending Sort with LINQ: [" +  string.Join(", ", sortedAscending) + "]");

            var sortedDescending = numbers.OrderByDescending(x => x);
            Console.WriteLine("Descending Sort with LINQ: [" +  string.Join(", ", sortedDescending) + "]");

            // Shuffle
            Console.WriteLine();
            Console.WriteLine("Shuffle with LINQ: [" + string.Join(", ", numbers.OrderBy(n => Guid.NewGuid())) + "]");

            // Custom Sorting Logic
            Console.WriteLine();
            numbers.Sort((a, b) => Math.Abs(a).CompareTo(Math.Abs(b)));
            Console.WriteLine("Sorted by Absolute Values: " + string.Join(", ", numbers));
        }
    }
}
