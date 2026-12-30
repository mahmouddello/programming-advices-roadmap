using System;
using System.Collections.Generic;

namespace Common.Extensions
{
    public static class CollectionExtensions
    {
        public static void Print<T>(this IEnumerable<T> items)
        {
            Console.WriteLine(string.Join(", ", items));
        }
    }
}
