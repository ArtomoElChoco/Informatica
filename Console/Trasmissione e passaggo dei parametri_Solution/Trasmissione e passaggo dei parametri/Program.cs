using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trasmissione_e_passaggo_dei_parametri
{
    internal class Program
    {
        static Random rnd = new Random();
        static void Main(string[] args)
        {
            //SCAMBIO DI 2 VARIABILI
            int a, b;
            a = 10;
            b = 30;
            Console.WriteLine("PRIMA DELLA TRASMISSIONE X VALORE");
            Console.WriteLine($"a: {a} - b: {b} ");
            //Procedura con due parametri ATTUALI TRASMESSI PER VALORE
            scambio_valore(a, b);
            Console.WriteLine("DOPO DELLA TRASMISSIONE X VALORE");
            Console.WriteLine($"a: {a} - b: {b} ");
            Console.WriteLine("SCAMBIO NON EFFETTUATO");
            a = 10;
            b = 30;
            Console.WriteLine("PRIMA DELLA TRASMISSIONE X REFERENZA");
            Console.WriteLine($"a: {a} - b: {b} ");
            //Procedura con due parametri ATTUALI TRASMESSI PER REFERENZA
            scambio_referenza(ref a, ref b);
            Console.WriteLine("DOPO DELLA TRASMISSIONE X VALORE");
            Console.WriteLine($"a: {a} - b: {b} ");
            Console.WriteLine("SCAMBIO EFFETTUATO");
            //CERCARE IL MAX E MIN DI 10 VALORI CASUALI
            //procedura senza parametri
            cercaMaxMin();
            //PROCEDURA CON DUE PARAMETRI TRASMESSI PER VALORE
            int max = int.MinValue;
            int min = int.MaxValue;
            cercaMaxMin_valore(max, min);
            Console.WriteLine($"DOPO L'ESECUZIONE --> max: {max} - min: {min}");
            Console.WriteLine($"Risultato: {(max + min) / 2}");
            //PROCEDURE CON DUE PARAMETRI TRASMESSI PER REFERENZA
            int maxx = int.MinValue;
            int minn = int.MaxValue;
            cercaMaxMin_referenza(ref maxx, ref minn);
            Console.WriteLine($"DOPO L'ESECUZIONE --> max: {maxx} - min: {minn}");
            Console.WriteLine($"Risultato: {(maxx + minn) / 2}");
            double media = cercaMaxMinMedia_referenza(ref maxx, ref minn);
            Console.WriteLine($"DOPO L'ESECUZIONE --> max: {maxx} - min: {minn} - media: {media}");

            Console.ReadKey();
        }

        private static double cercaMaxMinMedia_referenza(ref int maxx, ref int minn)
        {
            int x;
            double somma = 0;
            for (int i = 1; i <= 10; i++)
            {
                x = rnd.Next(1, 100);
                somma += x;
                if (x > maxx)
                    maxx = x;
                if (x < minn)
                    minn = x;
            }
            return somma / 10;
        }

        //INTESTAZIONE PROCEDURA CON 2 PF TRASMESSI PER REFERENZA
        private static void cercaMaxMin_referenza(ref int maxx, ref int minn)
        {
            int x;
            for (int i = 1; i <= 10; i++)
            {
                x = rnd.Next(1, 100);
                if (x > maxx)
                    maxx = x;
                if (x < minn)
                    minn = x;
            }
            Console.WriteLine($"DURANTE L'ESECUZIONE --> max: {maxx} - min: {minn}");
        }

        //INTESTAZIONE PROCEDURA CON 2 PF TRASMESSI PER VALORE
        private static void cercaMaxMin_valore(int max, int min)
        {
            int x;
            for (int i = 1; i <= 10; i++)
            {
                x = rnd.Next(1, 100);
                if (x > max)
                    max = x;
                if (x < min)
                    min = x;
            }
            Console.WriteLine($"DURANTE L'ESECUZIONE --> max: {max} - min: {min}");
        }

        //INTESTAZIONE DI PROCEDURA SENZA PARAMETRI
        private static void cercaMaxMin()
        {
            int max = int.MinValue;
            int min = int.MaxValue;
            int x;
            for(int i = 1; i<=10; i++)
            {
                x = rnd.Next(1, 100);
                if (x > max)
                    max = x;
                if (x < min)
                    min = x;
            }
            Console.WriteLine($"max: {max} - min: {min}");
        }
        //Intestazione procedura con due parametri formali per referenza
        private static void scambio_referenza(ref int n1, ref int n2)
        {
            int aus;
            aus = n1;
            n1 = n2;
            n2 = aus;
            Console.WriteLine("DOPO DELLA TRASMISSIONE X REFERENZA");
            Console.WriteLine($"a: {n1} - b: {n2} ");
        }

        //Intestazione procedura con due parametri formali per valore
        private static void scambio_valore(int n1, int n2)
        {
            int aus;
            aus = n1;
            n1 = n2;
            n2 = aus;
            Console.WriteLine("DOPO DELLA TRASMISSIONE X VALORE");
            Console.WriteLine($"a: {n1} - b: {n2} ");
        }
    }
}
