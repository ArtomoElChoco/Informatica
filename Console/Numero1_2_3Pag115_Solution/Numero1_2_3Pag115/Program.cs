using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Numero1_2_3Pag115
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] cognomi = {"Rossi", "Bianchi", "Verdi", "Russo", "Ferrari", "Esposito", "Colombo", "Romano", "Ricci", "Galli",
                                "Marchetti", "De Luca", "Moretti", "Barbieri", "Fontana", "Conti", "Greco", "Mancini", "Lombardi", "Ferri",
                                "Fabbri", "Giordano", "Cattaneo", "Rinaldi", "Martini", "Testa", "Caruso", "Piras", "Melis", "Serra"};
            string[] nomi = {"Luca", "Marco", "Giulia", "Francesca", "Matteo", "Alessia", "Davide", "Sara", "Giorgio", "Elena",
                             "Simone", "Chiara", "Andrea", "Marta", "Federico", "Laura", "Paolo", "Valentina", "Stefano", "Ilaria",
                             "Leonardo", "Sofia", "Riccardo", "Alice", "Tommaso", "Beatrice", "Nicola", "Camilla", "Edoardo", "Arianna"};
            string[] classi = {"1A", "1B", "1C", "2A", "2B", "2C", "3A", "3B", "3C", "4A",
                               "4B", "4C", "5A", "5B", "5C", "1D", "2D", "3D", "4D", "5D",
                               "1E", "2E", "3E", "4E", "5E", "1F", "2F", "3F", "4F", "5F"};
            string[] classiordinati = { "1A", "1A", "1D", "1E", "1F",
                                "2A", "2C", "2D", "2E", "2E", "2F",
                                "3A", "3A", "3A", "3B", "3C",
                                "4A", "4B", "4B", "4C", "4D", "4E", "4E", "4F",
                                "5A", "5C", "5C", "5D", "5E", "5F"};
            string[] cognomiOrdinati = {
                                "Barbieri","Bianchi","Caruso","Cattaneo","Colombo","Conti","De Luca","Esposito","Fabbri","Ferri",
                                "Ferrari","Fontana","Galli","Giordano","Greco","Lombardi","Mancini","Marchetti", "Martini", "Melis",
                                "Moretti","Piras","Ricci","Rinaldi","Romano","Rossi","Russo","Serra","Testa","Verdi"
};

            //stampaelenco(cognomi, nomi, classi);
            //es1(cognomi, nomi, classi);

            //stampaelenco(cognomi, nomi, classiordinati);
            //es2(cognomi, nomi, classiordinati);
            stampaelenco(cognomiOrdinati, nomi, classi);
            ricercabinaria(cognomiOrdinati, nomi, classi);
            Console.ReadKey();
        }

        private static void ricercabinaria(string[] cognomiOrdinati, string[] nomi, string[] classi)
        {
            Console.Write("Inserisci la classe: ");
            string cognome = Console.ReadLine();
            int sup = 0;
            int inf = cognomiOrdinati.Length-1;
            int metà;
            do
            {
                metà = (inf + sup) / 2;
                if (cognomiOrdinati[metà] != cognome)
                {
                    if (cognomiOrdinati[metà].CompareTo(cognome) > 0)
                        inf = metà - 1;
                    else
                        sup = metà + 1;
                }
            } while (cognomiOrdinati[metà] != cognome && sup<=inf);
            if (cognomiOrdinati[metà] == cognome)
                Console.WriteLine($"{cognomiOrdinati[metà]} {nomi[metà]} {classi[metà]}");
            else
                Console.WriteLine("Cognome non trovato");
        }

        private static void es2(string[] cognomi, string[] nomi, string[] classi)
        {
            Console.Write("Inserisci la classe: ");
            string classe = Console.ReadLine();
            // ROTTURA DI CHIAVE
            int i = 0;
            bool trovato = false;
            bool superato = false;
            while (!superato && i <= classi.Length - 1)
            {
                if (classi[i] == classe)
                {
                    Console.WriteLine($"{cognomi[i]} {nomi[i]}");
                    trovato = true;
                    i++;
                }
                else
                {
                    if (classi[i].CompareTo(classe) > 0)
                        superato = true;
                    else
                        i++;
                }
            }
            if (!trovato)
            {
                Console.WriteLine("Classe non trovata");
            }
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

        private static void es1(string[] cognomi, string[] nomi, string[] classi)
        {
            Console.Write("Inserisci la classe: ");
            string classe = Console.ReadLine();
            bool trovato = false;
            for (int i = 0; i < classi.Length; i++)
            {
                if (classi[i] == classe)
                {
                    Console.WriteLine($"{cognomi[i]} {nomi[i]}");
                    trovato = true;
                }
            }
                if (!trovato)
                {
                    Console.WriteLine("Classe non trovata");
                }
        }
    }
}
