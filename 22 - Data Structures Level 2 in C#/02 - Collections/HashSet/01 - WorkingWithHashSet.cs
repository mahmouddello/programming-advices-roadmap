using System;
using System.Collections.Generic;

namespace _02___Collections.HashSet
{
    internal class _01___WorkingWithHashSet
    {
        static void Main(string[] args)
        {
            HashSet<string> fruits = new HashSet<string>();

            fruits.Add("Apple");
            fruits.Add("Orange");
            fruits.Add("Banana");

            fruits.Add("Apple"); // This won't be added
            fruits.Add("Apple"); // This won't be added
            fruits.Add("Apple"); // This won't be added

            foreach (string fruit in fruits)
                Console.WriteLine(fruit);


        }
    }
}
