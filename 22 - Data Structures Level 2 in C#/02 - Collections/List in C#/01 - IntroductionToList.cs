using System;
using System.Collections.Generic;

namespace _02___Collections.List_in_C_
{
    internal class Person
    {
        int Id {  get; set; }
        string Name { get; set; }
    }

    internal class _01_IntroductionToList
    {
        static void Main(string[] args)
        {
            // 1 - T is a type parameter, so you can create a list of any type
            List<int> numbers = new List<int>();
            List<string> names = new List<string>();
            List<Person> people = new List<Person>();


            // 2 - The compiler rejects wrong types, and no casting is needed when reading:
            names.Add("Ali");
            // names.Add(5);          // Compile error
            string first = names[0];   // no cast needed

            // 3 - The first element is at index 0. An invalid index throws ArgumentOutOfRangeException:
            var list = new List<int> { 10, 20, 30 };
            Console.WriteLine(list[0]);   // 10
                                          // Console.WriteLine(list[3]);   // ArgumentOutOfRangeException

            // 4. Dynamic sizing: Unlike an array, a list grows as you add items. The mechanism is explained below.

            /*
             * Count vs Capacity
               Property |	Meaning
               --------------------- 
               Count	|  The number of elements actually in the list
               Capacity	|  The size of the internal array, i.e., how many elements it can hold before it needs to resize
             */

            list = new List<int>();
            Console.WriteLine($"{list.Count} / {list.Capacity}");   // 0 / 0

            list.Add(1);
            Console.WriteLine($"{list.Count} / {list.Capacity}");   // 1 / 4

            for (int i = 0; i < 4; i++) 
                   list.Add(i);
            Console.WriteLine($"{list.Count} / {list.Capacity}");   // 5 / 8
        }
    }
}
