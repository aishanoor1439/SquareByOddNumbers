using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Square_By_Odd_Numbers
{
    internal class Program
    {
        static int SquareUsingOddSeries(int n)
        {
            if (n == 1)
                return 1;
            else
                return SquareUsingOddSeries(n - 1) + (2 * n - 1);
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number: ");
            int num = int.Parse(Console.ReadLine());

            int result = SquareUsingOddSeries(num);

            Console.WriteLine($"Square of {num} is: {result}");
        }
    }
}
