using System.Collections.Generic;
using Common.Extensions;

namespace _05___HashSet_Collection
{
    internal class _07___SymmetricDifferenceOperation
    {
        static void Main(string[] args)
        {
            HashSet<int> set1 = new HashSet<int> { 1, 2, 3 };
            HashSet<int> set2 = new HashSet<int> { 3, 4, 5 };

            //Retaining elements unique to each set using SymmetricExceptWith.
            // Symmetric difference between set1 and set2
            set1.SymmetricExceptWith(set2);
            set1.Print();
        }
    }
}
