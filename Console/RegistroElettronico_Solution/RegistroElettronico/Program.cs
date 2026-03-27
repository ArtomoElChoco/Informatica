using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegistroElettronico
{
    internal class Program
    {
        static string[] cognomi = new string[] {"Allione","Atanasov","Azzolina","Bergese","Calvo",
                            "Cannella","Capatti","Chiarena","Cojocaru","Drago","Gaidano","Gallo",
                            "Ingargiola","Kitanovski","Manova","Mayam", "Picco","Racca","Revello",
                            "Sona","Soster","Tripi","Voinovski"};
        static string[] nomi = new string[] {"Pietro", "Valentine", "Davide", "Paolo", "Rebecca", "Francesco", "Andrea", "Simone", "Artiom",
                                      "Alessia", "Giacomo", "Martina", "Mattia", "Marko", "Stefania", "Aaron", "Luca", "Davide", "Stefano",
                                      "Fabrizio", "Gabriele", "Vasco", "Leonid"};
        static string[] materie = { "ITA", "STO", "ING", "MAT", "INF", "SIS", "TEC", "TEL", "MOT", "CON" };
        static int[,] voti = new int[cognomi.Length,materie.Length];
        static Random rnd = new Random();
        const int LUNGHEZZA_RIGA = 111;
        const int LUNGHEZZA_NOMINATIVO = 20;
        const int LUNGHEZZA_VOTO = 6;
        static void Main(string[] args)
        {
            Console.WriteLine("*** Registro Elettronico Classe 3B INF ***");
            CaricaVoti(voti);
            VisualizzaTabellone(cognomi, nomi, materie, voti);
            Console.ReadKey();
        }

        private static void VisualizzaTabellone(string[] cognomi, string[] nomi, string[] materie, int[,] voti)
        {
            DisegnaRiga();
            Console.Write("\nALUNNO/A".PadRight(LUNGHEZZA_NOMINATIVO));
            for(int i = 0; i < materie.Length; i++)
                Console.Write(materie[i].PadLeft(LUNGHEZZA_VOTO));
            Console.Write("MED".PadLeft(LUNGHEZZA_VOTO));
            Console.Write(" ESITO".PadRight(LUNGHEZZA_VOTO * 2));
            Console.WriteLine();
            DisegnaRiga();
            Console.WriteLine();
            for (int i = 0; i < cognomi.Length; i++)
                    ScriviDatiRiga(cognomi[i], nomi[i], voti, i, materie);
        }

        private static void ScriviDatiRiga(string c, string n, int[,] v, int i, string[] m)
        {
            ConsoleColor bgColor = Console.BackgroundColor = (i % 2 == 0) ? ConsoleColor.DarkBlue : ConsoleColor.Black;
            Console.BackgroundColor = bgColor;
            Console.Write($"{c} {n}".PadRight(LUNGHEZZA_NOMINATIVO - 1));
            int somma = 0, contaInsuff = 0;
            string materieInsuff = "";
            for(int j = 0; j < v.GetLength(1); j++)
            {
                Console.BackgroundColor = bgColor;
                int voto = v[i, j];
                if (voto < 5)
                {
                    materieInsuff += materie[j] + "";
                    Console.ForegroundColor = ConsoleColor.Red;
                    contaInsuff++;
                }
                else if (voto == 5)
                {
                    materieInsuff += materie[j] + " ";
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    contaInsuff++;
                }
                else
                    Console.ForegroundColor = ConsoleColor.Green;
                somma += voto;
                Console.Write(v[i, j].ToString().PadLeft(LUNGHEZZA_VOTO));
                Console.ResetColor();
            }
            double media = (double)somma / v.GetLength(1);
            Console.BackgroundColor = (media < 6) ? ConsoleColor.DarkRed : bgColor;
            Console.Write(media.ToString("f2").PadLeft(LUNGHEZZA_VOTO));
            string risultato;
            if (contaInsuff == 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                risultato = " PROMOSSO";
            }
            else if (contaInsuff > 3)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                risultato = " BOCCIATO";
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                risultato = $" RIMANDATO {materieInsuff}";
            }
            Console.BackgroundColor = bgColor;
            Console.Write(risultato.PadRight(LUNGHEZZA_VOTO*4));
            Console.ResetColor();
            Console.WriteLine();
        }

        private static void DisegnaRiga()
        {
            Console.Write("".PadLeft(LUNGHEZZA_RIGA, '-'));
        }

        private static void CaricaVoti(int[,] voti)
        {
            for (int i = 0; i < voti.GetLength(0); i++)
                for (int j = 0; j < voti.GetLength(1); j++)
                    voti[i, j] = rnd.Next(4, 11);
        }
    }
}
