using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Ese_Parcheggio_Artiom_Cojocaru
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int oraarrivo;
            int orapartenza;
            int deltaore;
            int costo;

            Console.WriteLine("Inserisci l'ora di arrivo: ");
            oraarrivo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Inserisci l'ora di partenza: ");
            orapartenza = Convert.ToInt32(Console.ReadLine());
            deltaore = orapartenza - oraarrivo;
            if (deltaore == 0)
                Console.WriteLine("Errore");
            else
            {
                if (deltaore == 1)
                    costo = 4;
                else
                {
                    if (deltaore >= 2 && deltaore <= 5)
                        costo = 4 + 3 + 3 + 3 + 3;
                    else
                    {
                        costo = 4 + 3 + 3 + 3 + 3 + 2;
                        Console.WriteLine("Il costo è di " + costo.ToString() + " euro");
                    }
                    Console.WriteLine("Il costo è di " + costo.ToString() + " euro");
                }
                Console.WriteLine("Il costo è di " + costo.ToString() + " euro");
            }
            Console.ReadKey();
        }
    }
}
