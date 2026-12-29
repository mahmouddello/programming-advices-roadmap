using System;
using System.Collections.Generic;

namespace _02___Collections.Exercises
{
    internal class Exercise_D1
    {
        /*
         * Write static List<int> RemoveDuplicates(List<int> input) that keeps the first occurrence of each value and preserves order. 
         * Use a Dictionary<int,bool> to track what you've seen (or a HashSet<int> if you prefer to research it). State the time complexity.
         */

        static List<int> RemoveDuplicates(List<int> input)
        {
            HashSet<int> seen = new HashSet<int>();
            List<int> result = new List<int>();

            foreach (int number in input)
                if (seen.Add(number)) // Add return false if the item already exists
                    result.Add(number);

            return result;
        }


        static void Main(string[] args)
        {
            List<int> input = new List<int>() { 1, 3, 1, 15, 4, 3, 6, 8, 9 ,8, 15 };

            List<int> output = RemoveDuplicates(input);

            Console.WriteLine(string.Join(", ", output));
        }
    }
}
