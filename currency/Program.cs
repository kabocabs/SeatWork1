using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace currency
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter currency in ($): ");
            string input = Console.ReadLine();
            if (double.TryParse(input.Replace(",", ""), out double dollar))
            {
                var (peso, yen) = ConvertCurrency(dollar);

                Console.WriteLine("\nDollar($)\tPhil Peso(P)\tJpn Yen(Y)");
                Console.WriteLine($"{dollar:N0}\t{peso:N2}\t{yen:N2}");
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
            }
        }

        private static (double peso, double yen) ConvertCurrency(double dollar)
        {
            double peso = dollar * 57.17;  
            double yen = dollar * 146.67;  
            return (peso, yen);
        }
    }
}
