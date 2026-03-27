using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Switch
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int m;
            int g;

            Console.WriteLine("Inserisci un giorno: ");
            g = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Inserisci un mese: ");
            m = Convert.ToInt32(Console.ReadLine());

            switch (m)
            {
                case 1:
                    Console.WriteLine("Inverno");
                    break;
                case 2:
                    Console.WriteLine("Primavera");
                    break;
                case 3:
                    Console.WriteLine("Estate");
                    break;
            }
            Console.ReadKey();
        }
    }
}
