using System;
using System.Collections.Generic;
using System.Linq;
using Common.Extensions;

namespace _05___HashSet_Collection
{
    internal class _04___UnionOperationHashSet
    {
        static void Main(string[] args)
        {
            HashSet<int> set1 = new HashSet<int> { 1, 2, 3 };
            HashSet<int> set2 = new HashSet<int> { 3, 4, 5 };
            
            // Union off set1 (unchanged) and set2 (unchanged)
            var newSet = set1.Union(set2);
            Console.WriteLine("Union of sets LINQ:");
            newSet.Print();

            // Union of set1 (changed) and set2 (unchanged) (HashSet Method)
            set1.UnionWith(set2);

            Console.WriteLine("Union of sets (HashSet Method):");
            set1.Print();
        }
    }
}
