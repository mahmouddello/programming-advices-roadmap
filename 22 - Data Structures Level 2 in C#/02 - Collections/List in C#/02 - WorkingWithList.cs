using System;
using System.Collections.Generic;

namespace _02___Collections.List_in_C_
{
    internal class _02_WorkingWithListOfInt
    {
        static void Main(string[] args)
        {
            // 1. Create an empty list of integers
            List<int> numbers = new List<int>();

            // 2. Add elements
            numbers.Add(1);
            numbers.Add(2);
            numbers.Add(3);
            numbers.Add(4);
            numbers.Add(5);

            // 3. Number of elements
            Console.WriteLine("Number of items in the list: " + numbers.Count);   // 5

            // 4. Read elements by index (zero-based)
            Console.WriteLine(numbers[0]);   // 1
            Console.WriteLine(numbers[4]);   // 5

            // 5. Modify an element
            numbers[1] = 500;
            Console.WriteLine(numbers[1]);   // 500

            // 6. Keep the console window open until a key is pressed
            Console.ReadKey();
        }
    }
}
