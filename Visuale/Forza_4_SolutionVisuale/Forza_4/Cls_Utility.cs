using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utility
{
    public class Cls_Utility
    {
        public static void Disegna_Menu()
        {
            
        }

        public static void Premi_Tasto()
        {
            Console.WriteLine("Premere un tasto per continuare");
            Console.ReadKey(true);
            Console.Clear();
        }

        public static int Inserisci_Intero(string messaggio = "Introduci un numero intero", int min = 1, int max = 100)
        {
            int n;
            do
            {
                Console.Write($"\n{messaggio} ({min}, {max}): ");
            } while (!int.TryParse(Console.ReadLine(), out n) || n < min || n > max);
            return n;
        }
    }
}
