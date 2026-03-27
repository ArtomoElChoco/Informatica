using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace n5_6_pag115
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] cognomi = new string[30]
{
    "Rossi", "Bianchi", "Verdi", "Rossi", "Gallo", "Fontana", "Marini", "Testa", "Greco", "Russo",
    "Ferrari", "Esposito", "Romano", "Colombo", "Bruno", "Gatti", "Costa", "Ferraro", "Moretti", "Barbieri",
    "Conti", "De Luca", "Rossi", "Lombardi", "Giordano", "Rizzo", "Ferri", "Marini", "Villa", "Parisi"
};

            string[] nomi = new string[30]
            {
    "Luca", "Marco", "Giulia", "Sara", "Paolo", "Anna", "Davide", "Chiara", "Francesco", "Elisa",
    "Matteo", "Laura", "Giorgio", "Silvia", "Stefano", "Marta", "Simone", "Elena", "Andrea", "Valentina",
    "Alessandro", "Ilaria", "Daniele", "Martina", "Riccardo", "Aurora", "Roberto", "Sofia", "Nicola", "Beatrice"
            };

            string[] squadre = new string[30]
            {
    "Juventus", "Milan", "Inter", "Roma", "Napoli", "Lazio", "Atalanta", "Fiorentina", "Torino", "Genoa",
    "Juventus", "Milan", "Inter", "Roma", "Napoli", "Lazio", "Atalanta", "Fiorentina", "Torino", "Genoa",
    "Milan", "Inter", "Juventus", "Roma", "Napoli", "Lazio", "Atalanta", "Fiorentina", "Inter", "Milan"
            };
            //stampaTabella(cognomi, nomi, squadre);
            //Console.Write("Inserisci la squadra da cercare: ");
            //string squadra=Console.ReadLine();
            //PRIMO ESERCIZIO:
            //cercare giocatori di squadra in input
            //cercaGiocatori1(cognomi, nomi, squadre, squadra);
            //SECONDO ESERCIZIO:
            //cercare giocatori di squadra in input
            //cercaGiocatori2(cognomi, nomi, squadre, squadra);
            //TERZO ESERCIZIO
            //contare per ogni quadra il numero di giocatori
            contaGiocatori(cognomi, nomi, squadre);
            //QUARTO ESERCIZIO
            //contare per ogni quadra il numero di giocatori in ordine decrescente
            contaGiocatoridecrescente(cognomi, nomi, squadre);
            Console.ReadKey();
        }

        private static void contaGiocatoridecrescente(string[] cognomi, string[] nomi, string[] squadre)
        {
            selectionSort(cognomi, nomi, squadre);
            stampaTabella(cognomi, nomi, squadre);
            string key = squadre[0];
            int cont = 1;
            //UTILIZZO 2 VETTORI PARALLELI DICHIARATI LOCALMENTE
            string[] sq = new string[squadre.Length];
            int[] cnt = new int[squadre.Length];
            int j = 0; //indice dei vettori ausiliari

            for (int i = 0; i < squadre.Length; i++)
            {
                if (squadre[i] == key)
                    cont++;
                else
                {
                    sq[j] = key;
                    cnt[j++] = cont;
                    key = squadre[i];
                    cont = 1;
                }
            }
            sq[j] = key;
            cnt[j++] = cont;
            Array.Resize(ref sq, j);
            Array.Resize(ref cnt, j);
            bubblesort(sq, cnt);
            Console.WriteLine();
            for(int i = 0; i < sq.Length; i++)
            {
                Console.WriteLine($"{sq[i]} {cnt[i]}");
            }
        }

        private static void bubblesort(string[] sq, int[] cnt)
        {
            int i = -1;
            bool scambio;
            int n = cnt.Length;
            int aus;
            string sybau;
            do
            {
                i++;
                scambio = false;
                for (int j = n-2; j >= i; j--)
                {
                    if (cnt[j] < cnt[j + 1])
                    {
                        aus = cnt[j];
                        cnt[j] = cnt[j + 1];
                        cnt[j + 1] = aus;
                        sybau = sq[j];
                        sq[j] = sq[j + 1];
                        sq[j + 1] = sybau;
                        scambio = true;
                    }
                }
            } while (i != n - 2 && scambio);
        }

        private static void contaGiocatori(string[] cognomi, string[] nomi, string[] squadre)
        {
            selectionSort(cognomi, nomi, squadre);
            stampaTabella(cognomi, nomi, squadre);

            //NB: in realtà elaboro solo il vettore squadre
            string key = squadre[0];
            int cont = 1;
            for(int i = 0; i < squadre.Length; i++)
            {
                if (squadre[i] == key)
                    cont++;
                else
                {
                    Console.WriteLine($"GIOCATORI DI {key}: {cont}");
                    key = squadre[i];
                    cont = 1;
                }
            }
            Console.WriteLine($"GIOCATORI DI {key}: {cont}");
        }

        private static void cercaGiocatori2(string[] cognomi, string[] nomi, string[] squadre, string squadra)
        {
            selectionSort(cognomi, nomi, squadre);
            //stampaTabella(cognomi, nomi, squadre);
            //insieme delle squadre ordinato e con ripetizioni
            //ricerca seq. caso 4 pag.94
            int i = 0;
            bool trovato = false;
            bool superato = false;
            int n=squadre.Length;
            while (!superato && i<= n-1)
            {
                if (squadre[i]==squadra)
                {
                    trovato = true;
                    Console.WriteLine($"{cognomi[i].PadRight(15)}{nomi[i].PadRight(15)}{squadre[i]}");
                    i++;
                }
                else
                {
                    if (squadre[i].CompareTo(squadra) > 0) //ho rotto la chiave???
                        superato = true;
                    else
                        i++;
                }
            }
            if (!trovato)
                Console.WriteLine("Squadra non trovata");
        }

        private static void selectionSort(string[] cognomi, string[] nomi, string[] squadre)
        {
            //ATTENZIONE sono vettori paralleli
            //pag.103 ordinamento del vettore squadre
            int n = squadre.Length;
            int posmin;
            string aus;
            for (int i = 0; i <= n-2; i++)
            {
                posmin=i;
                for (int j = i+1; j <= n-1; j++)
                {
                    if (squadre[posmin].CompareTo(squadre[j]) > 0)
                        posmin = j;
                }
                if(posmin!=i) //faccio lo scambio???
                {
                    aus = cognomi[i];
                    cognomi[i] = cognomi[posmin];
                    cognomi[posmin] = aus;
                    aus = cognomi[i];
                    nomi[i] = nomi[posmin];
                    nomi[posmin] = aus;
                    aus = squadre[i];
                    squadre[i] = squadre[posmin];
                    squadre[posmin] = aus;
                }
            }

        }

        private static void cercaGiocatori1(string[] cognomi, string[] nomi, string[] squadre, string squadra)
        {
            //insieme delle squadre disordinato e con ripetizioni
            //ricerca seq. caso 2 pag.92
            bool trovato = false;
            for (int i = 0; i < squadre.Length; i++)
                if (squadre[i] == squadra)
                {
                    trovato = true;
                    Console.WriteLine($"{cognomi[i].PadRight(15)}{nomi[i].PadRight(15)}{squadre[i]}");
                }
            if (!trovato)
                Console.WriteLine("Squadra non trovata");
        }

        private static void stampaTabella(string[] cognomi, string[] nomi, string[] squadre)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("COGNOME".PadRight(15)+"NOME".PadRight(15)+"SQUADRA");
            Console.ResetColor();
            for (int i = 0; i < cognomi.Length; i++)
                Console.WriteLine($"{cognomi[i].PadRight(15)}{nomi[i].PadRight(15)}{squadre[i]}");
        }
    }
}
