using System;
using System.Collections.Generic;

namespace _02___Collections.HashSet
{
    internal class _08___SetEqualsWithHashSet
    {
        static void Main(string[] args)
        {
            HashSet<int> set1 = new HashSet<int> { 1, 2, 3 };
            HashSet<int> set2 = new HashSet<int> { 1, 2, 3 };
            HashSet<int> set3 = new HashSet<int> { 3, 4, 5 };

            // SetEquals() does NOT care about ordering. It compares the elements in both sets to check whether they contain exactly the same elements.
            Console.WriteLine(set1.SetEquals(set2) ? "Set1 and Set2 Equal" : "Set 1 and Set2 not Equal");
            Console.WriteLine(set1.SetEquals(set3) ? "Set1 and Set3 Equal" : "Set 1 and Set3 not Equal");
        }
    }
}
