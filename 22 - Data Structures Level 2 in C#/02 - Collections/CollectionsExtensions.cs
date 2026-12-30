using System;
using System.Collections.Generic;

namespace _02___Collections.HashSet
{
    public static class CollectionsExtensions
    {
        public static void Print<T>(this IEnumerable<T> items)
        {
            Console.WriteLine(string.Join(", ", items));
        }
    }
}
