using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Ese_Multa_Artiom_Cojocaru
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double multa;
            int giorni;

            Console.WriteLine("Inserisci multa:");
            multa = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Inserisci giorni: ");
            giorni = Convert.ToInt32(Console.ReadLine());
            if (giorni > 14)
                multa = multa + (multa * 0.3);
            else
            {
                if (giorni > 7)
                    multa = multa + (multa * 0.1);
            }
            Console.WriteLine("La multa è di " + multa.ToString() + " euro");
            
                Console.ReadKey();
        }
    }
}
