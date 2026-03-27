using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ese26Pag52
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n;
            int i = 1, f = 1;

            do
            {
                Console.Write("Inserisci il numero: ");
                n = Convert.ToInt32(Console.ReadLine());
            }
            while (n <= 0);

            do
            {
                f = f * i;
                i = i + 1;
            }
            while (i <= n);

            Console.WriteLine($"Il fattoriale di {n} è {f}");

            Console.ReadKey();
        }
    }
}
