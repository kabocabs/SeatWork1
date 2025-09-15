using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Act1_prime_compos
{
    internal class Program
    {
       
        static void Main(string[] args)
        {

            Console.Write("Enter string: ");
            string input = Console.ReadLine();

            string[] parts = input.Split(' ', (char)StringSplitOptions.RemoveEmptyEntries);

            int count = 1;
            foreach (string part in parts)
            {
                if (int.TryParse(part, out int number))
                {
                    string result = IsPrime(number) ? "Prime" : "Composite";
                    Console.WriteLine($"{count}. {number}\t{result}");
                    count++;
                }
            }
        }

        private static bool IsPrime(int num)
        {
            if (num <= 1) return false;

            for (int i = 2; i <= Math.Sqrt(num); i++)
            {
                if (num % i == 0) return false;
            }

            return true;
        }
    }
}
 
