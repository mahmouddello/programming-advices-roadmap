using System;
using System.Collections.Generic;
using System.Linq;

namespace _02___Collections.Exercises
{
    internal class Exercise_D3
    {
        /*
         * Write static void RotateLeft(List<int> list, int k) that rotates the list in place. 
         * Test with k = 0, k > Count, and an empty list. 
         * Explain the cost of your approach and why Insert(0, ...) in a loop would be bad.
         */

        static void RotateLeft(List<int> numbers, int k)
        {
            if (numbers == null)
                throw new ArgumentNullException(nameof(numbers));

            int n = numbers.Count;
            if (n == 0)
                return;                 // must come before the modulo (k % 0 would crash)

            k %= n;                     // k > Count wraps around
            if (k < 0)
                k += n;                 // negative k = rotate right; -1 becomes n - 1
            if (k == 0)
                return;                 // nothing changes

            numbers.Reverse(0, k);          // block A
            numbers.Reverse(k, n - k);      // block B
            numbers.Reverse();              // whole list
        }

        static void Test(int[] data, int k)
        {
            var list = new List<int>(data);
            RotateLeft(list, k);
            Console.WriteLine("k=" + k + ": " + string.Join(", ", list));
        }

        static void Main(string[] args)
        {
            Test(new[] { 1, 2, 3, 4, 5 }, 0);    // 1, 2, 3, 4, 5
            Test(new[] { 1, 2, 3, 4, 5 }, 2);    // 3, 4, 5, 1, 2
            Test(new[] { 1, 2, 3, 4, 5 }, 5);    // 1, 2, 3, 4, 5   (k == Count)
            Test(new[] { 1, 2, 3, 4, 5 }, 7);    // 3, 4, 5, 1, 2   (k > Count, same as 2)
            Test(new[] { 1, 2, 3, 4, 5 }, 3);    // 4, 5, 1, 2, 3   (the case your version broke)
            Test(new[] { 1, 2, 3, 4, 5 }, 1);    // 2, 3, 4, 5, 1   (crashed in your version)
            Test(new[] { 1, 2, 3, 4, 5 }, -1);   // 5, 1, 2, 3, 4
            Test(new int[0], 3);                 // (empty line, no crash)
        }
    }
}
