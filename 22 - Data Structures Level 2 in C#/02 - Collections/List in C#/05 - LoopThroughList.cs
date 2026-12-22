using System;
using System.Collections.Generic;
using System.Linq;

namespace _02___Collections.List_in_C_
{
    internal class _05___LoopThroughList
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

            Console.WriteLine("Number of items in the list: " + numbers.Count);

            // 1. for loop
            for (int i = 0; i < numbers.Count; i++)
            {
                Console.Write(numbers[i] + " ");   // access by index
            }

            // 2. foreach loop
            Console.WriteLine();
            foreach (int number in numbers)
            {
                Console.Write(number + " ");       // access the value directly
            }

            // 3. List<T>.ForEach method
            Console.WriteLine();
            numbers.ForEach(number => Console.Write(number + " "));   // lambda expression

            // Fastest way to print (without loops)
            Console.WriteLine("\n" + string.Join(" ", numbers));

            Console.ReadKey();
        }
    }
}
