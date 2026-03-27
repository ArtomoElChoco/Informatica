using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fusioni_3B
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] a = {
    "Bianchi",
    "Conti",
    "DeLuca",
    "Esposito",
    "Ferrari",
    "Gallo",
    "Marino",
    "Rossi",
    "Russo",
    "Verdi"
};

            string[] b = {
    "Bianchi",
    "Colombo",
    "Costa",
    "DeLuca",
    "Esposito",
    "Ferrari",
    "Greco",
    "Lombardi",
    "Marino",
    "Moretti",
    "Ricci",
    "Rizzo",
    "Rossi",
    "Santoro",
    "Verdi"
};
            Merge_base(a, b);
            Console.ReadKey();
            string[] aa = {
    "Conti",
    "De Luca",
    "Esposito",
    "Ferrari",
    "Gallo",
    "Russo",
    "Verdi"
};

            string[] bb = {
    "Bianchi",
    "Colombo",
    "Costa",
    "DeLuca",
    "Greco",
    "Lombardi",
    "Marino",
    "Moretti",
    "Ricci",
    "Rizzo",
    "Rossi",
    "Santoro",
};
            Merge_tappo(aa, bb);
            Console.ReadKey();
        }

        private static void Merge_tappo(string[] a, string[] b)
        {
            string[] c=new string[a.Length+b.Length];
            const string TAPPO = "Zzz";
            //aggiungo il tappo al fondo dei 2 insiemi da fondere
            Array.Resize(ref a, a.Length + 1);
            int n = a.Length;
            a[n-1] = TAPPO; 
            Array.Resize(ref b, b.Length + 1);
            int m = b.Length;
            b[m - 1] = TAPPO;
            int i = 0;
            int j = 0;
            for (int k = 0; k <= n + m - 3; k++) //N.B.
                if (a[i].CompareTo(b[j]) > 0)
                    c[k] = b[j++];
                else
                    c[k]= a[i++];
            Stampa_vet(c, "MERGE TAPPO");
        }

        private static void Merge_base(string[] a, string[] b)
        {
            string[] c = new string[a.Length + b.Length];
            int i; //per vettore a
            int j; //per vettore b
            int k; //per vettore c
            //pag.111
            int n = a.Length;
            int m = b.Length;
            i = 0;
            j = 0;
            k = -1;
            do
            {
                k++;
                if (a[i].CompareTo(b[j]) > 0)
                    c[k] = b[j++];
                else
                {
                    if (a[i] == b[j])
                    {
                        c[k] = a[i++];
                        j++;
                    }
                    else
                        c[k] = a[i++];
                }
            } 
            while (i<=n-1 && j <= m-1); //ciclo fino a quando non finisco uno dei 2 insiemi da fondere
            if (i > n - 1) //se ho finito il vettore a
                for (int h = j; h <= m - 1; h++) //copio il rimanente dell'insieme b
                    c[++k] = b[h];
            else
                for (int h = i; h <= n-1; h++) //copio il rimanente dell'insieme b
                    c[++k] = a[h];
            Array.Resize(ref c, k+1);
            Stampa_vet(c, "MERGE DI BASE");
        }

        private static void Stampa_vet(string[] v, string msg)
        {
            Console.WriteLine(msg);
            for (int i = 0; i < v.Length; i++)
                Console.WriteLine(v[i]);
        }
    }
}
