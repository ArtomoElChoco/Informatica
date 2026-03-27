using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettori
{
    internal class Program
    {
        static Random rnd = new Random(); //variabile globale
        static void Main(string[] args)
        {
            //Variabili locali, solo per il main
            int n; //lunghezza del vettore
            //input lunghezza
            do
            {
                Console.Write("Inserisci la lunghezza del vettore: ");
            }
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 0);
            int[] a = new int[n];
            //caricamento vettore
            for(int i = 0; i < n; i++) //dichiarazione di un vettore
            {
                a[i] = rnd.Next(1, 101);
            }
            for(int i = 0; i < n; i++)
            {
                Console.WriteLine($"--> {i}: {a[i]}");
            }

            //media vettore
            int somma = 0;
            for(int i = 0; i < n; i++)
            {
                somma += a[i];
            }
            Console.WriteLine($"La media del vettore è: {(somma / n).ToString("F2")}");

            //massimo vettore
            int max = int.MinValue;
            for(int i = 0; i < n; i++)
            {
                if (a[i] > max)
                    max = a[i];
            }
            Console.WriteLine($"Il valore massimo del vettore è: {max}");

            //minimo vettore
            int min = int.MaxValue;
            for(int i = 0; i < n; i++)
            {
                if (a[i] < min)
                    min = a[i];
            }
            Console.WriteLine($"Il valore minimo del vettore è: {min}");

            //contare quante volte compare x nel vettore
            int x, c = 0;
            do
            {
                Console.Write("Inserisci il numero che vuoi trovare: ");
            }
            while(!int.TryParse( Console.ReadLine(), out x) || x > 100 || x < 1);
            for(int i = 0; i < n; i++)
            {
                if (a[i] == x)
                    c++;
            }
            Console.WriteLine($"Il numero {x} è stato trovato {c} volte");

            int sp = 0, sd = 0;

            for(int i = 0; i < n; i++)
            {
                if (a[i] % 2 == 0)
                    sp += a[i];
                else
                    sd += a[i];
            }
            Console.WriteLine($"La somma dei valori pari è {sp} e dei valori dispari è {sd}");

            Console.ReadKey();
        }
    }
}
