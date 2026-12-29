using System;
using System.Collections.Generic;
using System.Linq;

namespace _02___Collections.Exercises
{
    internal class Exercise_D4
    {
        /*
         * Read a sentence, split it into words, count each word (case-insensitive, ignore punctuation), 
         * then print the words sorted by count descending, then alphabetically. 
         * Use TryGetValue for counting, then LINQ for sorting. Explain why the sorted result is not a dictionary.
         */

        static void PrintWordFrequencies(string sentence)
        {
            if (string.IsNullOrWhiteSpace(sentence))
                return;

            string[] words = sentence.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries); ;
            var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (var word in words)
            {
                counts.TryGetValue(word, out int count);   // count = 0 if the word is new
                counts[word] = count + 1;
            }

            var sorted = counts
                .OrderByDescending(kvp => kvp.Value)
                .ThenBy(kvp => kvp.Key, StringComparer.OrdinalIgnoreCase);

            foreach (KeyValuePair<string, int> keyValuePair in sorted)
            {
                Console.WriteLine($"{keyValuePair.Key} : {keyValuePair.Value}");
            }
        }

        static void Main(string[] args)
        {
            string t1 = "Hello,   World Mahmoud!";

            PrintWordFrequencies(t1);
        }
    }
}
