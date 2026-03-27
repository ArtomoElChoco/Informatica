using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prova
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n, r;
            string sol = "";

            Console.Write("Inserisci numero in decimale: ");
            n = Convert.ToInt32(Console.ReadLine());
            do
            {
                r = n % 2;
                sol = r.ToString() + sol;
                n = n / 2;

            }
            while (n > 0);
            Console.WriteLine(sol);

            Console.ReadKey();
        }
    }
}
