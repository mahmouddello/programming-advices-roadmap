using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Schema;

namespace _02___Collections.HashSet
{
    internal class _05___IntersectionOperationHashSet
    {
        static void Main(string[] args)
        {
            HashSet<int> set1 = new HashSet<int> { 1, 2, 3 };
            HashSet<int> set2 = new HashSet<int> { 3, 4, 5 };

            /*
               - It is the LINQ function. 
               - The result is a new Intersected sequence, therefore set1 and set2 are kept unchanged. 
               - The result is new IEnumerable<T>.
             */
            var set3 = set1.Intersect(set2);
            set3.Print();

            /*
               - It is the method of Hashset. 
               - The result is a modified set1 and set2 keep unchanged.
               - No return value due the result is a modified set1.
             */
            set1.IntersectWith(set2);
            set1.Print();
        }
    }
}
