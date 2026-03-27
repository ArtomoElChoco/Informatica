using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_conversioni
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int scelta;
            int n;
            int r;
            string binario = "";
            string exa = "";
            bool success, successo;
            int l, s = 0, i = 0;
            do
            {
                Console.WriteLine("--> CONVERSIONI TRA BASI <--");
                Console.WriteLine();
                Console.WriteLine("1. Da DEC a BIN");
                Console.WriteLine("2. Da DEC a EXA");
                Console.WriteLine("3. Da BIN a DEC");
                Console.WriteLine("   0. ESCI");
                do
                {
                    Console.Write("SCELTA --> ");
                    scelta = Convert.ToInt32(Console.ReadLine());
                } 
                while (scelta < 0 || scelta > 3);
                
                switch(scelta)
                {
                    case 1:
                        Console.WriteLine("Da DECIMALE a BINARIO");
                        do
                        {
                            Console.Write("Inserisci il numero da convertire --> ");
                            n = Convert.ToInt32(Console.ReadLine());
                        } 
                        while (n<=0);
                        do
                        {
                            r = n % 2;
                            binario = r.ToString() + binario;
                            n = n / 2;
                        } 
                        while (n!=0);
                        Console.WriteLine(binario);
                        break;
                    case 2:
                        Console.WriteLine("Da DECIMALE a ESADECIMALE");
                        do
                        {
                            Console.Write("Inserisci il numero da convertire --> ");
                        }
                        while (!int.TryParse(Console.ReadLine(), out n));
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
                        break;
                    case 3:
                        Console.WriteLine("Da BINARIO a DECIMALE");

                        do
                        {
                            Console.Write("Inserisci il numero dei bit (lunghezza): ");
                            success = int.TryParse(Console.ReadLine(), out l);
                        }
                        while (!success || l <= 0);

                        do
                        {
                            do
                            {
                                Console.Write("Inserisci numero: ");
                                successo = int.TryParse(Console.ReadLine(), out n);
                            }
                            while (!successo || n != 0 && n != 1);

                            if (n == 1)
                            {
                                s = (int)(s + Math.Pow(2, i));
                                i = i + 1;
                            }
                            else
                                i = i + 1;

                        }
                        while (i != l);

                        Console.WriteLine(s);
                        break;
                    case 0:
                        Console.WriteLine("Fine programma");
                        break;
                }
                Console.WriteLine("Premi un tasto per continuare...");
                Console.ReadKey();
                Console.Clear();
            }
            while (scelta != 0);
        }
    }
}
