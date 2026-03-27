using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Cani
{
    public class ClsCani
    {
        static Random rnd = new Random();
        public static void VisualizzaTabella(string[] cani, string[] speci, int[] voti)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("CANI".PadRight(10) + "SPECIE".PadRight(16) + "VOTI");
            Console.ResetColor();
            for (int i = 0; i < cani.Length; i++)
            {
                Console.WriteLine(cani[i].PadRight(10) + speci[i].PadRight(16) + voti[i]);
            }
        }

        public static void CercaCaniSpecie(string[] cani, string[] speci)
        {
            Console.Write("INSERISCI LA SPECIE DESIDERATA: ");
            string specie = Console.ReadLine();
            bool trovato = false;
            for (int i = 0; i < speci.Length; i++)
            {
                if (speci[i] == specie)
                {
                    Console.WriteLine(cani[i].PadRight(10) + speci[i]);
                    trovato = true;
                }
            }
            if (!trovato)
                Console.WriteLine("Non ci sono cani di quella specie");
        }

        public static void OrdinaInBaseAllaSpecie(string[] cani, string[] speci, int[] voti)
        {
            int n = cani.Length;
            int posmin;
            string aus;
            int ausi;
            for (int i = 0; i < n - 2; i++)
            {
                posmin = i;
                for (int j = i + 1; j <= n - 1; j++)
                    if (speci[posmin].CompareTo(speci[j]) > 0)
                        posmin = j;
                if (posmin != i)
                {
                    aus = cani[i];
                    cani[i] = cani[posmin];
                    cani[posmin] = aus;
                    aus = speci[i];
                    speci[i] = speci[posmin];
                    speci[posmin] = aus;
                    ausi = voti[i];
                    voti[i] = voti[posmin];
                    voti[posmin] = ausi;
                }
            }
            VisualizzaTabella(cani, speci, voti);
            Console.ReadKey(true);
        }

        internal static void CercaCaniSpecieOrdinato(string[] cani, string[] speci, int[] voti)
        {
            //ric. sequenzial su insieme ordinato e con ripetizioni
            Console.Write("INSERISCI LA SPECIE DESIDERATA: ");
            string specie = Console.ReadLine();
            int n = cani.Length;
            int i = 0;
            bool trovato = false;
            bool superato = false;
            while(!superato && i <= n - 1)
            {
                if (speci[i] == specie)
                {
                    Console.WriteLine(cani[i].PadRight(10) + speci[i].PadRight(16) + voti[i]);
                    trovato = true;
                    i++;
                }
                else {
                    if (speci[i].CompareTo(specie) > 0)
                        superato = true;
                    else
                        i++;
                }
            }
            if (!trovato)
                Console.WriteLine("Non ci sono cani di quella specie");
        }

        internal static void ContaCaniPerSpecie(string[] speci)
        {
            int n = speci.Length;
            string key = speci[0];
            int cont = 1;
            for(int i = 1; i < n; i++)
            {
                if (speci[i] == key)
                    cont++;
                else
                {
                    Console.WriteLine(key.PadRight(20) + cont);
                    cont = 1;
                    key = speci[i];
                }
            }
            Console.WriteLine(key.PadRight(20) + cont);
        }

        public static void CaricaVoti(int[] voti)
        {
            for(int i = 0; i < voti.Length; i++)
            {
                voti[i] = rnd.Next(1, 100);
            }
        }

        internal static void CalcolaMediaVotiCaniSpecie(string[] speci, int[] voti)
        {
            Console.Write("INSERISCI LA SPECIE DESIDERATA: ");
            string specie = Console.ReadLine();
            int n = speci.Length;
            int i = 0;
            int somma = 0;
            int cont = 0;
            bool superato = false;
            while (!superato && i <= n - 1)
            {
                if (speci[i] == specie)
                {
                    somma += voti[i];
                    cont++;
                    i++;
                }
                else
                {
                    if (speci[i].CompareTo(specie) > 0)
                        superato = true;
                    else
                        i++;
                }
            }
            if (cont == 0)
                Console.WriteLine("Non ci sono cani di quella specie");
            else
                Console.WriteLine($"La media dei voti dei cani della razza {specie} è {((double)somma / cont).ToString("F2")}");
        }

        internal static void CalcolaMediaVotiCaniPerOgniSpecie(string[] speci, int[] voti)
        {
            double MaxMedia = double.MinValue;
            string maxSpecie = null;
            double media;
            int n = speci.Length;
            string key = speci[0];
            int somma = voti[0];
            int cont = 1;
            for (int i = 1; i < n; i++)
            {
                if (speci[i] == key)
                {
                    cont++;
                    somma += voti[i];
                }
                else
                {
                    media = (double)somma / cont;
                    Console.WriteLine(key.PadRight(20) + media.ToString("F2"));
                    cont = 1;
                    key = speci[i];
                    somma = voti[i];
                }
            }
            media = (double)somma / cont;
            Console.WriteLine(key.PadRight(20) + media.ToString("F2"));
        }

        internal static void MediaVotiCaniSpecieMinima(string[] speci, int[] voti)
        {
            double max = double.MaxValue;
            string specmin = " ";
            double media;
            int n = speci.Length;
            string key = speci[0];
            int somma = voti[0];
            int cont = 1;
            for (int i = 1; i < n; i++)
            {
                if (speci[i] == key)
                {
                    cont++;
                    somma += voti[i];
                }
                else
                {
                    media = (double)somma / cont;
                    //Console.WriteLine(key.PadRight(20) + media.ToString("F2"));
                    if (media < max)
                    {
                        max = media;
                        specmin = key;
                    }
                    cont = 1;
                    key = speci[i];
                    somma = voti[i];
                }
            }
            media = (double)somma / cont;
            //Console.WriteLine(key.PadRight(20) + media.ToString("F2"));
            if (media < max)
            {
                max = media;
                specmin = key;
            }

            Console.WriteLine($"La razza con la media dei voti minore è {specmin}: {max.ToString("F2")}");
        }

        internal static void OrdinaCani(string[] cani, string[] speci, int[] voti)
        {
            int ausi;
            string aus;
            int i = -1;
            bool scambio = false;
            int n = cani.Length;
            do
            {
                i++;
                scambio = false;
                for (int j = n-2; j >= i; j--)
                {
                    if (cani[j].CompareTo(cani[j+1]) > 0)
                    {
                        aus = cani[j];
                        cani[j] = cani[j++];
                        cani[j++] = aus;
                        aus = speci[j];
                        speci[j] = speci[j++];
                        speci[j++] = aus;
                        ausi = voti[j];
                        voti[j] = voti[j++];
                        voti[j++] = ausi;
                        scambio = true;
                    }
                }
            } while (i!=n-2 && scambio);
            VisualizzaTabella(cani, speci, voti);
        }

        internal static void RicercaBinaria(string[] cani, string[] speci, int[] voti)
        {
            throw new NotImplementedException();
        }
    }
}
