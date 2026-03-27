using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ElaboraTabelleArray
{
    internal class Program
    {
        //Dichiaro la struttura (tracciato record) della tabella
        public struct studente
        {
            public int matricola; //Chiave primaria
            public string cognome;
            public string nome;
            public string classe;
        }
        static void Main(string[] args)
        {
            int[] a = new int[10];
            //Dichiaro la tabella e la istanzio
            studente[] studenti = new studente[3];
            CaricaTabella(studenti);
            StampaTabella(studenti);
            Console.Write("Inserisci cognome studente da cercare: ");
            string cognome = Console.ReadLine();
            CercaStudente(studenti, cognome);
            Console.ReadKey();
        }

        private static void CercaStudente(studente[] studenti, string cognome)
        {
            bool trovato = false;
            for (int i = 0; i < studenti.Length; i++) {
                if (studenti[i].cognome == cognome) {
                    trovato = true;
                    Console.WriteLine($"{studenti[i].matricola.ToString().PadRight(3)} | {studenti[i].cognome.ToString().PadRight(12)} | {studenti[i].nome.ToString().PadRight(12)} | {studenti[i].classe.ToString()}");
                }
            }
            Console.WriteLine(!trovato ? "Studente non trovato" : "");
        }

        private static void StampaTabella(studente[] studenti)
        {
            Console.Clear();
            Console.WriteLine("MATR".PadRight(6) + "COGNOME".PadRight(16) + "NOME".PadRight(12) + "CLASSE");
            for (int i = 0; i < studenti.Length; i++) {
                Console.WriteLine($"{studenti[i].matricola.ToString().PadRight(3)} | {studenti[i].cognome.ToString().PadRight(12)} | {studenti[i].nome.ToString().PadRight(12)} | {studenti[i].classe.ToString()}");
            }
        }

        private static void CaricaTabella(studente[] studenti)
        {
            //Caricamento via tastiera
            for (int i = 0; i < studenti.Length; i++)
            {
                Console.Clear();
                studenti[i].matricola = i + 1; //Progressivo --> chiave primaria artificiale
                Console.Write("Inserisci cognome: ");
                studenti[i].cognome = Console.ReadLine();
                Console.Write("Inserisci nome: ");
                studenti[i].nome = Console.ReadLine();
                Console.Write("Inserisci classe: ");
                studenti[i].classe = Console.ReadLine();
            }
        }
    }
}
