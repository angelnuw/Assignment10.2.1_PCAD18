using System;
using System.Linq;

namespace Assignment10._2._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 2, -1, 3, -3, 10, -200 };

            var positiveNumbers = from n in numbers
                                  where n > 0
                                  select n;

            Console.WriteLine("Positive numbers: ");
            Console.WriteLine("{ " + string.Join(",", positiveNumbers) + " }");
        }
    }
}
