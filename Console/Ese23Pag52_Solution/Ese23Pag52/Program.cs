using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ese23Pag52
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n;
            int i = 2;

            do
            {
                Console.Write("Inserisci un numero positivo: ");
                n = Convert.ToInt32(Console.ReadLine());
            }
            while (n <= 1);

            do
            {
                int c = i;
                c = c % 2;
                if (c == 0)
                {
                    Console.WriteLine(i);
                    i = i + 1;
                }
                else
                    i = i + 1;
            }
            while (i <= n);



            Console.ReadKey();
        }
    }
}
