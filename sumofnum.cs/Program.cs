using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sumofnum.cs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 1, 2, 3, 4, 5 };
            int sum = SumCalculator.Sum(numbers);
            Console.WriteLine("Sum of numbers: " + sum);    
        }

        // Nested class inside Program
        public class SumCalculator
        {
            public static int Sum(int[] numbers)
            {
                int total = 0;
                foreach (int num in numbers)
                {
                    total += num;
                }
                return total;
            }
        }
    }
}
