using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfrontoOrdinamenti
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] a;
            int[] b;
            ClsOrdinamenti.stampaintestazione();
            for (int i = 10000; i <= 50000; i += 10000)
            {
                a = new int[i]; //istanzio il vettore
                ClsOrdinamenti.carica_vettore(a);
                b = new int[a.Length];
                Array.Copy(a, b, a.Length);
                long nticksel = ClsOrdinamenti.selection_sort(a);
                long ntickbubb = ClsOrdinamenti.bubble_sort(b);

                ClsOrdinamenti.stampa_riga(i, nticksel, ntickbubb);
            }
                Console.ReadKey();
        }
    }
}
