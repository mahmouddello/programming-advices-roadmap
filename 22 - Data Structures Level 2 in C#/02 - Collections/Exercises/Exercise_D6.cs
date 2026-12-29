using System;
using System.Collections;
using System.Collections.Generic;

namespace _02___Collections.Exercises
{
    internal class Exercise_D6
    {
        static Dictionary<string, int> ConvertToDictionary(Hashtable hashtable, out int skipped)
        {
            if (hashtable == null || hashtable.Count == 0)
            {
                skipped = 0;
                return new Dictionary<string, int>();
            }

            skipped = 0;
            var dictionary = new Dictionary<string, int>();

            foreach (DictionaryEntry entry in hashtable)
            {
                if (entry.Key is string key && entry.Value is int value)
                    dictionary[key] = value;
                else
                    skipped++;
            }

            return dictionary;
        }

        static void Main(string[] args)
        {
            Hashtable hashtable = new Hashtable();

            hashtable.Add("Mahmoud", 23);
            hashtable.Add("Ahmad", 25);
            hashtable.Add("Great", 31);
            hashtable.Add("Anas", 24);

            // Cases to test
            hashtable.Add(188, "33");
            hashtable.Add(808, "China");
            hashtable.Add(404, '!');

            var dictionary = ConvertToDictionary(hashtable, out int skipped);

            foreach(KeyValuePair<string, int> item in dictionary)
            {
                Console.WriteLine($"Key: {item.Key}, Value: {item.Value}");
            }

            Console.WriteLine($"\nTotal skipped entries: {skipped}");
        }
    }
}
