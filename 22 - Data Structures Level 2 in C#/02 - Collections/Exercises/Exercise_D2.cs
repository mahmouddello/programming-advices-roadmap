using System;
using System.Collections.Generic;
using System.Text;

namespace _02___Collections.Exercises
{
    internal class Exercise_D2
    {
        /*
         * Given Dictionary<string,int> stock, write static string Describe(Dictionary<string,int> stock, string item) 
         * that returns "<item>: <n> left", "<item>: out of stock" when the quantity is 0, 
         * or "<item>: unknown" when the key doesn't exist. Use TryGetValue once.
         */

        static string Describe(Dictionary<string, int> stock, string item)
        {
            if (string.IsNullOrWhiteSpace(item))
                return "no item specified";

            if (stock is null)
                throw new ArgumentNullException(nameof(stock));

            if (!stock.TryGetValue(item, out var count))
                return $"{item}: unknown";

            return count <= 0 ? $"{item}: out of stock" : $"{item}: {count} left";
        }

        static void Main(string[] args)
        {
            var inventory = new Dictionary<string, int>
            {
                ["CaptureCard"] = 4,
                ["ShortHDMI"] = 100,
                ["Battery"] = 0
            };

            Console.WriteLine(Describe(inventory, "CaptureCard"));
            Console.WriteLine(Describe(inventory, "Battery"));
            Console.WriteLine(Describe(inventory, "Processor"));

            Console.WriteLine(Describe(inventory, ""));          // no item specified
            Console.WriteLine(Describe(inventory, null));        // no item specified
            Console.WriteLine(Describe(inventory, "battery"));   // unknown (case-sensitive keys)

            // try to send null dictionary
            try { Describe(null, "x"); }
            catch (ArgumentNullException ex) { Console.WriteLine(ex.ParamName); }   // stock
        }
    }
}
