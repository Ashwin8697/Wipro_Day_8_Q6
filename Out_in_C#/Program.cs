using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Out_in_C_
{
    internal class Program
    {
        static void Calculate(int a, int b, out int sum, out int product, out int remainder , out int subtract)
        {
            sum = a + b;
            product = a * b;
            remainder = a % b;
            subtract = a - b;
        }

        static void Main()
        {
            int s, p, r , sub;

            Calculate(5, 3, out s, out p, out r , out sub);

            Console.WriteLine("Sum: " + s);
            Console.WriteLine("Product: " + p);
            Console.WriteLine("remainder: " + r);
            Console.WriteLine("Subtract: " + sub);

        }
    }
}


