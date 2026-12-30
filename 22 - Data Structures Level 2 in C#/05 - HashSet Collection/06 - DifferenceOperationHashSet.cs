using System.Collections.Generic;
using System.Linq;
using Common.Extensions;

namespace _05___HashSet_Collection
{
    internal class _06___DifferenceOperationHashSet
    {
        static void Main(string[] args)
        {
            HashSet<int> set1 = new HashSet<int> { 1, 2, 3 };
            HashSet<int> set2 = new HashSet<int> { 3, 4, 5 };

            var set3 = set1.Except(set2); // LINQ
            set3.Print();

            //  modifies the current HashSet<T> in place by removing all elements that exist in a specified collection. It performs a mathematical set
            set1.ExceptWith(set2); // HashSet Method
            set1.Print();
        }
    }
}
