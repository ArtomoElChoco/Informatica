using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Esercitazione_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = 0;

            do
            {
                n = n + 1;
                Console.WriteLine(n);
            }
            while (n > 0);
            Console.ReadKey();
        }
    }
}
