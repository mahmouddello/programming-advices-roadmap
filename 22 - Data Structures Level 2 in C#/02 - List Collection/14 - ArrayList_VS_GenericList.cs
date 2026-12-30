using System.Collections;
using System.Collections.Generic;

namespace _02___List_Collection
{
    internal class _14_ArrayList_VS_GenericList
    {
        static void Main(string[] args)
        {
            ArrayList numbersArrayList = new ArrayList(); // Non-Generic
            List<int> numbersList = new List<int>(); // Generic

            // Allows adding data from different types (Uses boxing to convert it to an object)
            numbersArrayList.Add("Hello");
            numbersArrayList.Add(12);

            numbersList.Add(10);
            // numbersList.Add("World"); // Compile-Time Error (Can't add different types to the same list)

            // Access by index
            int number = (int)numbersArrayList[0]; // Run-Time Error
            // string number2 = numbersList[0]; // Compile-Time Error
        }
    }
}
