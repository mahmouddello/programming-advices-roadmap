using System;

namespace _01___Boxing_and_Unboxing
{
    internal class Boxing
    {
        static void Main()
        {
            int a = 10;
            object box = a;   // Boxing (copy)
            a = 20;

            Console.WriteLine(a);   // 20
            Console.WriteLine(box); // 10  <- the box kept the old copy
        }
    }
}
