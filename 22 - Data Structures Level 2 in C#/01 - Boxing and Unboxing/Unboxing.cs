using System;

namespace _01___Boxing_and_Unboxing
{
    internal class Unboxing
    {
        static void Main(string[] args)
        {
            int a = 10;
            object box = a;   // Boxing (copy)

            a = 15; // This won't affect the box

            int unboxedA = (int)box;
            Console.WriteLine($"Unboxed Value: {unboxedA}");
        }
    }
}
