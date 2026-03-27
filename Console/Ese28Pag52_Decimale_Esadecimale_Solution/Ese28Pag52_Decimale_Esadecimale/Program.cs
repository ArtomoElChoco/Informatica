using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ese28Pag52_Decimale_Esadecimale
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n, r = 0;
            string exa = "";

            do {
                Console.Write("Inserisci un numero in decimale: ");
            }
            while(!int.TryParse(Console.ReadLine(), out n));
            do
            {
                r = n % 16;
                if (r > 9)
                {
                    switch (r)
                    {
                        case 10:
                            exa = "A" + exa;
                            break;
                        case 11:
                            exa = "B" + exa;
                            break;
                        case 12:
                            exa = "C" + exa;
                            break;
                        case 13:
                            exa = "D" + exa;
                            break;
                        case 14:
                            exa = "E" + exa;
                            break;
                        case 15:
                            exa = "F" + exa;
                            break;

                    }
                }
                else
                    {
                    exa = r.ToString() + exa;
                }
                    n = n / 16;
            }
            while (n >= 1);

            Console.WriteLine(exa);

            Console.ReadKey();
        }
    }
}
