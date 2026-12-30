using System;
using System.Collections.Generic;

namespace _05___HashSet_Collection
{
    internal class _10_IsSuperSet
    {
        /*
            Superset: 
            - Set A is superset of Set B if every element of B is also found in A.
            - The two sets are allowed to be completely identical.

            Proper Superset:
            - Set A is proper superset of Set B if A is a superset of B, and A contains at least one element
            - that it is not in B.
            - The two setis cannot be equal
         */
        static void Main()
        {
            HashSet<int> set1 = new HashSet<int> { 1, 2, 3, 4, 5 };
            HashSet<int> set2 = new HashSet<int> { 2, 3 };

            // IsSuperSet : true
            Console.WriteLine("set1 is a superset of set2: " + set1.IsSupersetOf(set2));

            // IsProperSuperset
            Console.WriteLine($"Set 1 is proper superset of set2: {set1.IsProperSupersetOf(set2)}");
        }
    }
}
