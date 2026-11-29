using System;
using System.Collections.Generic;

namespace PresentationLayer
{
    public class FibonacciTest
    {
        private static void FibSeries(int count, int prev = 0, int next = 1)
        {
            if (count <=0) return;

            Console.Write($"{prev} ");
            FibSeries(count - 1, next, prev + next);
        }

        public static void Main(string[] args)
        {
            FibSeries(7);
        }
    }
} 
