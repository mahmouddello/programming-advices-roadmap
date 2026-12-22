using System;
using System.Collections.Generic;

namespace _02___Collections.List_in_C_
{
    internal class _03_InsertElementsIntoList
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            // Insert at last (end)
            numbers.Add(11);
            Console.WriteLine("Numbers list after adding 11 at the end: " + string.Join(", ", numbers));

            // Insert at Beginning
            numbers.Insert(0, 0);
            Console.WriteLine("Numbers list after adding 0 at the beginning: " + string.Join(", ", numbers));

            // Insert list of a number at a certain position
            numbers.InsertRange(5, new List<int> { 54, 55 }); // Accepts any IEnumerable<T>
            Console.WriteLine("Numbers list after adding 54, 55 at the index 5: " + string.Join(", ", numbers));
        }
    }
}
