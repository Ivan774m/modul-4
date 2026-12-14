using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Leason1
{
    public class Math
    {
        public int Sum(int[] numbers)
        {
            var result = 0;

            foreach (var number in numbers)
            {
                result += number;
            }

            return result;
        }

        public int Max(int[] numbers)
        {
            var result = numbers[0];
            foreach (var number in numbers)
            {
                if (number > result)
                {
                    result = number;
                }
            }
            return result;
        }


        public int Min(int[] numbers)
        {
            var result = numbers[0];
            foreach (var number in numbers)
            {
                if (number < result)
                {
                    result = number;
                }
            }
            return result;
        }

        public int factorial(int number)
        {
            var result = 1;
            for (int i = 1; i <= number; i++)
                      result *= i;
            return result;
        }
    }
}
