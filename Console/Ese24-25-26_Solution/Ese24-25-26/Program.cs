using System;

namespace Ese24_25_26
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Uso indice i per vettore a
            // Uso indice j per vettore b
            // Uso indice k per vettore c
            int[] a = { 11, 23, 16, 45, 34, 99, 24 };
            int[] b = { 12, 15, 45, 34, 97, 24 };
            stampavettor(a, "STAMPA VETTORE a");
            stampavettor(b, "STAMPA VETTORE b");
            //unione(a, b);
            //intersezione(a, b);
            differenza(a, b);

            Console.ReadKey();
        }

        private static void differenza(int[] a, int[] b)
        {
            int[] c = new int[a.Length];
            int j;
            int k = 0;
            for (int i = 0; i < a.Length; i++) {
                j = 0;
                while (a[i] != b[j] && j < b.Length-1)
                {
                    j++;
                }
                if (a[i] != b[j])
                {
                    c[k++] = a[i];
                }
            }
            Array.Resize(ref c, k);
            stampavettor(c, "STAMPA DIFFERENZA");
        }

        private static void intersezione(int[] a, int[] b)
        {
            int[] c;
            if (a.Length > b.Length)
            {
                c = new int[a.Length];
            }
            else
            {
                c = new int[b.Length];
            }
            int j;
            int k = 0;
            for (int i = 0; i < a.Length; i++)
            {
                j = 0;
                while (a[i] != b[j] && j!=b.Length-1) {
                    j++;
                }
                if (a[i] == b[j])
                {
                    c[k++] = a[i];
                }
            }
            Array.Resize(ref c, k);
            stampavettor(c, "STAMPA INTERSEZIONE");
        }

        private static void unione(int[] a, int[] b)
        {
            int[] c = new int[a.Length+b.Length];
            int j;
            Array.Copy(a, c, a.Length);
            int k = a.Length;
            for(int i = 0; i < b.Length; i++)
            {
                j = 0;
                while (b[i] != a[j] && j != b.Length-1)
                {
                    j++;
                }
                if (b[i] != a[j])
                    c[k++] = b[i];
            }

            //resize()
            Array.Resize(ref c, k);
            stampavettor(c, "UNIONE");
        }

        private static void stampavettor(int[] a, string msg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(msg);
            Console.ResetColor();
            for(int i = 0; i < a.Length; i++)
            {
                Console.Write($"{a[i]} ");
            }
            Console.WriteLine("");
        }
    }
}
