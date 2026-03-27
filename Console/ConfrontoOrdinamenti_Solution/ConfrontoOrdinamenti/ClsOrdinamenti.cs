using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfrontoOrdinamenti
{
    internal class ClsOrdinamenti
    {
        static Stopwatch swsel = new Stopwatch();
        static Stopwatch swbubb = new Stopwatch();
        static Random rnd = new Random();
        public static void carica_vettore(int[] v)
        {
            for (int i = 0; i < v.Length; i++)
            {
                v[i] = Genera_casuale(1, 100001);
            }
        }
        public static long bubble_sort(int[] v)
        {
            //pag.106
            swbubb.Reset();
            swbubb.Start();
            long n_p_sel = 0;
            long n_c_sel = 0;
            long n_s_sel = 0;
            int i = -1;
            bool scambio;
            int n = v.Length;
            int aus;
            do //conta il n° passi (da 1 a n-1)
            {
                n_p_sel++;
                i++;
                scambio = false;
                for (int j = n - 2; j >= i; j--) //conta il n° di confronti (fisso ad ogni passo)
                {
                    n_c_sel++;
                    if (v[j] > v[j + 1])
                    {
                        n_s_sel++;
                        aus = v[j];
                        v[j] = v[j + 1];
                        v[j + 1] = aus;
                        scambio = true;
                    }
                }
            }
            while (i != n - 2 && scambio);
            swbubb.Stop();
            long tick = swbubb.ElapsedTicks;
            //stampa_risultati(n_p_sel, n_c_sel, n_s_sel, tick);
            return tick;
        }

        public static long selection_sort(int[] v)
        {
            //pag.103
            swsel.Reset();
            swsel.Start();
            long n_p_sel = 0;
            long n_c_sel = 0;
            long n_s_sel = 0;
            int posmin;
            int aus;
            int n = v.Length;
            for (int i = 0; i <= n - 2; i++) //conta il n° di passi (FISSO)
            {
                n_p_sel++;
                posmin = i;
                for (int j = i + 1; j <= n - 1; j++) //conta il n° di confronti (FISSO ad ogni passo)
                {
                    n_c_sel++;
                    if (v[posmin] > v[j])
                    {
                        posmin = j;
                    }
                }
                if (posmin != i) //verifico se scambiare
                {
                    //scambio
                    n_s_sel++;
                    aus = v[i];
                    v[i] = v[posmin];
                    v[posmin] = aus;
                }
            }
            swsel.Stop();
            long tick = swsel.ElapsedTicks;
            //stampa_risultati(n_p_sel, n_c_sel, n_s_sel, tick);
            return tick;
        }
        public static void stampaElenco(int[] v, string msg)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(msg);
            Console.ResetColor();
            for (int i = 0; i < v.Length; i++)
                Console.WriteLine(v[i]);
        }
        private static int Genera_casuale(int min, int max)
        {
            return rnd.Next(min, max + 1);
        }

        public static int InserisciIntero(string messaggio = "Introduci un numero intero: ", int min = 1, int max = 100) //parametro formale, cambia il messaggio in base alla scelta del creator
        {
            int n;
            do
            {
                Console.Write("\n" + messaggio);
            } while (!int.TryParse(Console.ReadLine(), out n) || n < min || n > max);
            return n;
        }

        private static void stampa_risultati(long npassi, long nconfront, long nscamb, long t)
        {
            Console.ForegroundColor= ConsoleColor.Red;
            Console.WriteLine("RISULTATI DELL'ORDINAMENTO");
            Console.ResetColor();
            Console.WriteLine($"Numero di passi: {npassi} - Numero di confronti: {nconfront} - Numero di scambi: {nscamb} - Tempo d'esecuzione: {t.ToString("#,#")}");
        }

        public static void stampaintestazione()
        {
            Console.WriteLine("".PadLeft(69, '-'));
            Console.Write("|"); Console.Write("N.".PadLeft(3));
            Console.Write("|".PadLeft(10)); Console.Write("TICK SELECTION");
            Console.Write("|".PadLeft(15)); Console.Write("TICK BUBBLE");
            Console.WriteLine("|".PadLeft(15));
            Console.WriteLine("".PadLeft(69, '-'));
        }

        internal static void stampa_riga(int i, long nticksel, long ntickbubb)
        {
            Console.WriteLine("".PadLeft(69, '-'));
            Console.Write("|"); Console.Write(i.ToString("#,#").PadLeft(3));
            Console.Write("|".PadLeft(10)); Console.Write(nticksel.ToString("#,#"));
            Console.Write("|".PadLeft(15)); Console.Write(ntickbubb.ToString("#,#"));
            Console.WriteLine("|".PadLeft(15));
            Console.WriteLine("".PadLeft(69, '-'));
        }
    }
}
