using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    public class Factorial
    {
        public int number;
        public int factorial = 1;

        public void getFactorial(int n)
        {
            number = n;

            for (int i = number; i > 1; i--)
            {
                factorial = factorial * i;
            }
            Console.WriteLine($"Faktorial = {factorial}");
        }
    }
}
