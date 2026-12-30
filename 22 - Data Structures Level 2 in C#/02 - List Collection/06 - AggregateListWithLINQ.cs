using System;
using System.Collections.Generic;
using System.Linq;

namespace _02___List_Collection
{
    internal class _06___AggregateListWithLINQ
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            Console.WriteLine($"Sum: {numbers.Sum()}");
            Console.WriteLine($"Average: {numbers.Average()}");
            Console.WriteLine($"Minimum: {numbers.Min()}");
            Console.WriteLine($"Maximum: {numbers.Max()}");
            Console.WriteLine($"Count: {numbers.Count()}");
        }
    }
}
