using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02___Collections.List_in_C_
{
    internal class _09___Contains_Exists_Find_FindAll_Any_WithListOfInt
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 44, 22, -55, 666, 9, -6, 345, -11, 3, 3 };

            // .Contains: Checks if is the list contains a specific element
            bool containsNine = numbers.Contains(9);
            Console.WriteLine("List contains 9: " + containsNine);

            // .Exists: Checks if any element in the list matches a specified condition.
            bool negativeExists = numbers.Exists(n => n < 0);
            Console.WriteLine($"List {(negativeExists ? "does" : "doesn't")} contain negative numbers");

            // .Finds: the first element that matches a condition. If no match is found, it returns the default value for the type
            int firstNegative = numbers.Find(n => n < 0);
            Console.WriteLine("First negative number: " + firstNegative);

            // .FindAll: Retrieves all elements that match a specific condition.
            List<int> allNegatives = numbers.FindAll(n => n < 0);
            if (allNegatives.Count > 0)
                Console.WriteLine("All Negative Numbers: " + string.Join(", ", allNegatives));

            // .Any: Check if any of the elements in the list satisfy a given condition.
            // It's similiar to .Exists, but it's a LINQ method
            bool anyGreaterThan100 = numbers.Any(n => n > 100);
            Console.WriteLine("Any numbers greater than 100: " + anyGreaterThan100);

        }
    }
}
