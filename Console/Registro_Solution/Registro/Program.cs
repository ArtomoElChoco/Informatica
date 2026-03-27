using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Registro
{
    internal class Program
    {
        static string[] cognomi = new string[] {"Allione","Atanasov","Azzolina","Bergese","Calvo",
            "Cannella","Capatti","Chiarena","Cojocaru","Drago","Gaidano","Gallo",
            "Ingargiola","Kitanovski","Manova","Mayam", "Picco","Racca","Revello",
            "Sona","Soster","Tripi","Voinovski"};
        static string[] nomi = new string[] {"Pietro","Valentin","Davide","Paolo","Rebecca",
            "Francesco","Andrea","Simone","Artiom","Alessia","Giacomo","Martina",
            "Mattia","Marko","Stefania","Aaron", "Luca","Davide","Stefano",
            "Fabrizio","Gabriele","Vasco","Leonid"};
        static string[] materie = { "ITA", "STO", "ING", "MAT", "INF", "SIS", "TEC", "TEL", "MOT", "CON" };
        static int[,] voti = new int[cognomi.Length, materie.Length];

        static Random rnd = new Random();

        const int LUNGHEZZA_RIGA = 111;
        const int LUNGHEZZA_NOMINATIVO = 22;
        const int LUNGHEZZA_VOTO = 6;

        static void Main(string[] args)
        {
            Console.WriteLine("*** Registro Elettronico Classe 3 INF. B ***");
            CaricaVoti(voti);
            VisualizzaTabellone(cognomi, nomi, materie, voti);
            Console.ReadKey();
        }

        private static void VisualizzaTabellone(string[] cognomi, string[] nomi, string[] materie, int[,] voti)
        {
            // Intestazione
            DisegnaRiga();
            Console.Write("\nALUNNO/A".PadRight(LUNGHEZZA_NOMINATIVO));
            for (int i = 0; i < materie.Length; i++)
                Console.Write(materie[i].PadLeft(LUNGHEZZA_VOTO));
            Console.Write("MED".PadLeft(LUNGHEZZA_VOTO));
            Console.Write(" ESITO".PadRight(LUNGHEZZA_VOTO * 4));
            Console.WriteLine();
            DisegnaRiga();
            Console.WriteLine();

            // Dati
            int nPromossi = 0, nRimandati = 0, nBocciati = 0;
            for (int i = 0; i < cognomi.Length; i++) { 
                int contaInsuff = ScriviDatiRiga(cognomi[i], nomi[i], voti, i, materie);
                if (contaInsuff == 0)
                    nPromossi++;
                else if (contaInsuff < 4)
                    nRimandati++;
                else 
                    nBocciati++;
            }

            StampaMedieMaterie(materie, voti);

            Console.WriteLine();
            Console.WriteLine($"N.PROMOSSI: {nPromossi}");
            Console.WriteLine($"N.RIMANDATI: {nRimandati}");
            Console.WriteLine($"N.BOCCIATI: {nBocciati}");
        }

        private static void StampaMedieMaterie(string[] m, int[,] v)
        {
            DisegnaRiga();
            Console.BackgroundColor = ConsoleColor.DarkMagenta;
            Console.Write("\nMEDIA MATERIA".PadRight(LUNGHEZZA_NOMINATIVO));
            for (int j = 0; j < m.Length; j++)
            {
                int somma = 0;
                for (int i = 0; i < v.GetLength(0); i++)
                    somma += v[i, j];
                double media = (double)somma / v.GetLength(0);
                Console.Write($"{media.ToString("f1").PadLeft(LUNGHEZZA_VOTO)}");
            }
            Console.Write("".PadLeft(LUNGHEZZA_VOTO * 5));
            Console.ResetColor();
            Console.WriteLine();
            DisegnaRiga();
        }

        private static int ScriviDatiRiga(string c, string n, int[,] v, int i, string[] m)
        {
            ConsoleColor bgColor = (i % 2 == 0) ? ConsoleColor.DarkBlue : ConsoleColor.Black;
            Console.BackgroundColor = bgColor;
            Console.Write($"{c} {n}".PadRight(LUNGHEZZA_NOMINATIVO - 1));

            int somma = 0, contaInsuff = 0;
            string materieInsuff = "";
            for (int j = 0; j < v.GetLength(1); j++)
            {
                Console.BackgroundColor = bgColor;

                int voto = v[i, j];
                if (voto < 5)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    contaInsuff++;
                    materieInsuff += materie[j] + " ";
                }
                else if (voto == 5)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    contaInsuff++;
                    materieInsuff += materie[j] + " ";
                }
                else
                    Console.ForegroundColor = ConsoleColor.Green;
                somma += voto;

                Console.Write(voto.ToString().PadLeft(LUNGHEZZA_VOTO));
                Console.ResetColor();
            }

            double media = (double)somma / v.GetLength(1);
            Console.BackgroundColor = (media < 6) ? ConsoleColor.DarkRed : bgColor;
            Console.Write(media.ToString("f2").PadLeft(LUNGHEZZA_VOTO));

            string risultato;
            if (contaInsuff == 0)
            {
                risultato = " PROMOSSO";
                Console.ForegroundColor = ConsoleColor.DarkGreen;
            }
            else if (contaInsuff > 3)
            {
                risultato = " BOCCIATO";
                Console.ForegroundColor = ConsoleColor.DarkRed;
            }
            else
            {
                risultato = $" RIPARA -> {materieInsuff}";
                Console.ForegroundColor = ConsoleColor.DarkYellow;
            }
            Console.BackgroundColor = bgColor;
            Console.Write(risultato.PadRight(LUNGHEZZA_VOTO * 4));
            Console.ResetColor();

            Console.WriteLine();
            return contaInsuff;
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
