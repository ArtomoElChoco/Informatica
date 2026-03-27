using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace palle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double n;
            do {
                Console.Write("Quante palle hai: ");
            }
            while(!double.TryParse(Console.ReadLine(), out n));

            switch (n)
            {
                case 0:
                    Console.WriteLine("Donna");
                    break;
                case 1:
                    Console.WriteLine("Heil Hitler");
                    break;
                case 2:
                    Console.WriteLine("Grande");
                    break;
                case 3:
                    Console.WriteLine("Mi fai paura");
                    break;
            }

            Console.ReadKey();
        }
    }
}
