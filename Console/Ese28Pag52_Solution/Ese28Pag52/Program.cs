using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ese28Pag52
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int l, n, i = 0;
            double s = 0;
            bool success, successo;

            do
            {
                Console.Write("Inserisci il numero dei bit (lunghezza): ");
                success = int.TryParse(Console.ReadLine(), out l);
            }
            while (!success || l <= 0);

            do
            {
                do
                {
                    Console.Write("Inserisci numero: ");
                    successo = int.TryParse(Console.ReadLine(), out n);
                }
                while (!successo || n != 0 && n != 1);

                if (n == 1)
                {
                    s = s + Math.Pow(2, i);
                    i = i + 1;
                }
                else
                    i = i + 1;

            }
            while (i != l);

            Console.WriteLine(s);

            Console.ReadKey();
        }
    }
}
