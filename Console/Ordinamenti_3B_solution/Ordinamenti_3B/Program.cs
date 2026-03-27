using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ordinamenti_3B
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] cognomi1 = {"Rossi", "Bianchi", "Verdi", "Russo", "Ferrari", "Esposito", "Colombo", "Romano", "Ricci", "Galli",
            "Marchetti", "De Luca", "Moretti", "Barbieri", "Fontana", "Conti", "Greco", "Mancini", "Lombardi", "Ferri",
            "Fabbri", "Giordano", "Cattaneo", "Rinaldi", "Martini", "Testa", "Caruso", "Piras", "Melis", "Serra"};
            stampaElenco(cognomi1, "Elenco di partenza disordinato");
            selection_sort(cognomi1);
            stampaElenco(cognomi1, "Elenco di partenza ordinato con selection_sort");
            Console.ReadKey();
            string[] cognomi2 = {"Rossi", "Bianchi", "Verdi", "Russo", "Ferrari", "Esposito", "Colombo", "Romano", "Ricci", "Galli",
            "Marchetti", "De Luca", "Moretti", "Barbieri", "Fontana", "Conti", "Greco", "Mancini", "Lombardi", "Ferri",
            "Fabbri", "Giordano", "Cattaneo", "Rinaldi", "Martini", "Testa", "Caruso", "Piras", "Melis", "Serra"};
            stampaElenco(cognomi2, "Elenco di partenza disordinato");
            bubble_sort(cognomi2);
            stampaElenco(cognomi2, "Elenco di partenza ordinato con bubble_sort");
            Console.ReadKey();
        }

        private static void bubble_sort(string[] cognomi)
        {
            //pag.106
            int i = -1;
            bool scambio;
            int n=cognomi.Length;
            string aus;
            do //conta il n° passi (da 1 a n-1)
            {
                i++;
                scambio = false;
                for (int j = n-2; j>=i; j--) //conta il n° di confronti (fisso ad ogni passo)
                    if (cognomi[j].CompareTo(cognomi[j+1])>0)
                    {
                        aus = cognomi[j];
                        cognomi[j] = cognomi[j + 1];
                        cognomi[j + 1] = aus;
                        scambio = true;
                    }
            } 
            while (i!=n-2 && scambio);      
        }

        private static void selection_sort(string[] cognomi)
        {
            //pag.103
            int posmin;
            string aus;
            int n=cognomi.Length;
            for (int i = 0; i <= n-2; i++) //conta il n° di passi (FISSO)
            {
                posmin = i;
                for (int j = i + 1; j <= n - 1; j++) //conta il n° di confronti (FISSO ad ogni passo)
                    if (cognomi[posmin].CompareTo(cognomi[j])>0)
                        posmin = j;
                if(posmin!=i) //verifico se scambiare
                {
                    //scambio
                    aus = cognomi[i];
                    cognomi[i] = cognomi[posmin];
                    cognomi[posmin] = aus;
                }
            }
        }

        private static void stampaElenco(string[] cognomi, string msg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(msg);
            Console.ResetColor();
            for (int i = 0; i < cognomi.Length; i++)
                Console.WriteLine(cognomi[i]);
        }
    }
}
