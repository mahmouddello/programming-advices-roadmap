using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02___Collections.List_in_C_
{
    internal class _10___Contains_Exists_Find_FindAll_Any_WithListOfString
    {
        static void Main(string[] args)
        {
            List<string> words = new List<string> { "apple", "banana", "cherry", "date", "elderberry", "fig", "grape", "honeydew" };

            bool containsApple = words.Contains("apple");
            Console.WriteLine("List contains 'apple': " + containsApple);

            bool existsLengthFive = words.Exists(word => word.Length == 5);
            Console.WriteLine("List contains a word of length 5: " + existsLengthFive);

            // Finds the first string that matches a condition. Returns null if no match is found.
            string firstLongWord = words.Find(word => word.Length > 5);
            Console.WriteLine("First word longer than 5 characters: " + firstLongWord);

            // Retrieves all strings that match a specific condition.
            List<string> longWords = words.FindAll(word => word.Length > 5);
            Console.WriteLine("Words longer than 5 characters: " + string.Join(", ", longWords));

            // Any Method Checks if any of the strings in the list satisfy a given condition.
            bool anyStartsWithA = words.Any(word => word.StartsWith("a"));
            Console.WriteLine("Any words starting with 'a': " + anyStartsWithA);
        }
    }
}
