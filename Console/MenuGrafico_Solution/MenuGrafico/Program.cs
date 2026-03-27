using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MenuGrafico
{
    internal class Program
    {
        static void Main(string[] args)
        {
            char scelta;
            do
            {
                DisegnaMenu();
                scelta = Console.ReadKey(true).KeyChar;
                switch(scelta)
                {
                    case 'a':
                    case 'A':
                        Console.WriteLine("Hai scelto A");
                        Console.ReadKey(true);
                        break;
                    case 'b':
                    case 'B':
                        Console.WriteLine("Hai scelto B");
                        Console.ReadKey(true);
                        break;
                    case 'c':
                    case 'C':
                        Console.WriteLine("Hai scelto C");
                        Console.ReadKey(true);
                        break;
                    case 'q':
                    case 'Q':
                        break;
                    default:
                        Console.WriteLine("Scelta non ammessa!");
                        Console.ReadKey(true);
                        break;
                }
            }
            while (scelta != 'q' && scelta != 'Q');
        }

        private static void DisegnaMenu()
        {
            Console.Clear();
            Console.WriteLine("*** ESEMPIO MENU ***");
            Console.WriteLine("A. ESERCIZIO A");
            Console.WriteLine("B. ESERCIZIO B");
            Console.WriteLine("C. ESERCIZIO C");
            Console.WriteLine("\nQ. ESCI");
            Console.WriteLine("\nInserisci la SCELTA");
        }
    }
}
