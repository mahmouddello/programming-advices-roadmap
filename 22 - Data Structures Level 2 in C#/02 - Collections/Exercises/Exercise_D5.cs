using System;
using System.Collections.Generic;

namespace _02___Collections.Exercises
{
    internal class Exercise_D5
    {
        /*
         * Given a `List<int>` and a `target`, return the **indexes** of two numbers that add up to the target, 
         * in **O(n)** using a dictionary. Compare with the nested-loop version (O(n²)) using `Stopwatch` on 20,000 numbers.
         * Hint: for each number, ask whether `target - number` has already been seen.*
         */

        static List<int> ReturnIndexOfTwo(List<int> numbers, int target)
        {
            Dictionary<int, int> numberAndIndex = new Dictionary<int, int>();
            var secondNumber = 0;

            for (int i = 0; i < numbers.Count; i++)
            {
                secondNumber = target - numbers[i];

                // if the second number exists in dictionary, return the current index, and other's number index
                if (numberAndIndex.TryGetValue(secondNumber, out int index))
                    return new List<int> { i, index };

                // if partner doesn't exist, add the current number and it's index to dictionary
                numberAndIndex[numbers[i]] = i;
            }

            return null;
        }

        static List<int> ReturnIndexOfTwo2(List<int> list, int target)
        {
            var secondNum = 0;

            for (int i = 0;i < list.Count; i++)
            {
                secondNum = target - list[i];

                // now search for the second num in a second loop
                for (int j = i + 1; j < list.Count; j++)
                    if (secondNum == list[j]) 
                        return new List<int> { i, j };
            }

            return null;
        }

        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            List<int> indicies = ReturnIndexOfTwo(numbers: numbers, target: 9);
            List<int> indicies2 = ReturnIndexOfTwo2(list: numbers, target: 9);

            if (indicies != null)
            {
                Console.WriteLine("Pairs found on indices: " + string.Join(", ", indicies));
            }

            if (indicies2 != null)
            {
                Console.WriteLine("Pairs found on indices: " + string.Join(", ", indicies2));
                return;
            }

            Console.WriteLine("No Pairs Found!");
        }
    }
}
