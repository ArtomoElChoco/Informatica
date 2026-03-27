using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ese29Pag52
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n;
            Console.Write("Inserisci un numero: ");
            n = Convert.ToInt32(Console.ReadLine());

            Console.Write($"I fattori di {n} sono: ");
            for (int i = 1; i <= n / 2; i++) {
                if (n % i == 0)
                    Console.Write($"{i}, ");
            }
            Console.Write($"{n}");

            Console.ReadKey();
        }
    }
}
