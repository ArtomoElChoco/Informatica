using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace Numero4Pag115
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] cognomi = {"Rossi", "Bianchi", "Verdi", "Russo", "Ferrari", "Esposito", "Colombo", "Romano", "Ricci", "Galli",
                                "Marchetti", "De Luca", "Moretti", "Barbieri", "Rossi", "Conti", "Greco", "Mancini", "Lombardi", "Ferri",
                                "Fabbri", "Giordano", "Cattaneo", "Rinaldi", "Martini", "Bianchi", "Caruso", "Piras", "Melis", "Serra"};
            string[] nomi = {"Luca", "Marco", "Giulia", "Francesca", "Matteo", "Alessia", "Davide", "Sara", "Giorgio", "Elena",
                             "Simone", "Chiara", "Andrea", "Marta", "Federico", "Laura", "Paolo", "Valentina", "Stefano", "Ilaria",
                             "Leonardo", "Sofia", "Riccardo", "Alice", "Tommaso", "Beatrice", "Nicola", "Camilla", "Edoardo", "Arianna"};
            stampaelenco(cognomi, nomi);
            ordinamento(cognomi, nomi);
            Console.Write("Inserisci il cognome da cercare: ");
            string cognome = Console.ReadLine();
            Console.Write("Inserisci il nome da cercare: ");
            string nome = Console.ReadLine();
            //ricercabinaria(cognomi, nomi, cognome, nome);
            ricercasequenziale(cognomi, nomi, cognome, nome);
            Console.ReadKey();

        }

        private static void ricercasequenziale(string[] cognomi, string[] nomi, string cognome, string nome)
        {
            int i = 0;
            int n = cognomi.Length;
            string x = cognome + nome;
            string nominativo = cognomi[i] + nomi[i];
            while (nominativo.CompareTo(x) < 0 && i != n-1)
            {
                i++;
                nominativo = cognomi[i] + nomi[i];
                Console.WriteLine(nominativo);
            }
            if (nominativo == x)
                Console.WriteLine($"Trovato in posizione {i}");
            else
                Console.WriteLine("Non trovato");
        }

        private static void ricercabinaria(string[] cognomi, string[] nomi, string cognome, string nome)
        {
            int n = cognomi.Length;
            int sup = 0;
            int inf = n - 1;
            int meta;
            string nominativo;
            string x = cognome + nome;
            do
            {
                meta = (inf + sup) / 2;
                nominativo = cognomi[meta] + nomi[meta];
                if (nominativo != x)
                {
                    if (nominativo.CompareTo(x) > 0)
                        inf = meta - 1;
                    else
                        sup = meta + 1;
                }

            } while (nominativo != x && sup <= inf);
            if (nominativo == x)
                Console.WriteLine($"Trovato in pos {meta}");
            else
                Console.WriteLine("Non trovato");
        }

        private static void ordinamento(string[] cognomi, string[] nomi)
        {
            int Posmin;
            string nominativo1, nominativo2;
            string aus;
            for(int i = 0;i <= cognomi.Length-2; i++) // conta numero passi (fisso)
            {
                Posmin = i;
                for(int j = i+1; j <= cognomi.Length-1; j++) // conta numeri confronti (fisso ad ogni passo)
                {
                    nominativo1 = cognomi[Posmin] + nomi[Posmin];
                    nominativo2 = cognomi[j] + nomi[j];
                    if(nominativo1.CompareTo(nominativo2) > 0)
                    {
                        Posmin = j;
                    }
                }
                if(Posmin != i)
                {
                    aus = cognomi[i];
                    cognomi[i] = cognomi[Posmin];
                    cognomi[Posmin] = aus;
                    aus = nomi[i];
                    nomi[i] = nomi[Posmin];
                    nomi[Posmin] = aus;
                }
            }
            stampaelenco(cognomi, nomi);
        }

        private static void stampaelenco(string[] cognomi, string[] nomi)
            {
                string intestazione = "COGNOME".PadRight(12) + "NOME";
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(intestazione);
                Console.ResetColor();
                Console.WriteLine("");
                string riga = string.Empty;
                for (int i = 0; i < cognomi.Length; i++)
                {
                    riga = cognomi[i].PadRight(12) + nomi[i];
                    Console.WriteLine(riga);
                }
            }
    }
}
