using System;

namespace Week4_Workshop
{
    internal class ParameterDemo
    {
        // Method 1: Increase using ref
        public void Increase(ref int number)
        {
            number += 10;
        }

        // Method 2: Assign full name using out
        public void GetFullName(out string fullname)
        {
            fullname = "Naina Shigh Gauli";
        }

        // Method 3: Sum all numbers using params
        public int SumAll(params int[] numbers)
        {
            int sum = 0;
            foreach (int n in numbers)
            {
                sum += n;
            }
            return sum;
        }
    }
}
