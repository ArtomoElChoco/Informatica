using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace n17_18_19_20_21_22_23
{
    internal class Program
    {
        static Random rnd = new Random();
        static void Main(string[] args)
        {
            string[] cantanti = new string[30]
       {
            "Ultimo", "Giorgia", "Tananai", "Lazza", "Maneskin",
            "Elodie", "Annalisa", "Madame", "Lazza", "Irama",
            "Sangiovanni", "Giorgia", "Francesca Michielin", "Alfa", "Boomdabash",
            "Rkomi", "Coez", "Fedez", "J-Ax", "Achille Lauro",
            "Mahmood", "Giorgia", "Lazza",
            "Levante", "Mahmood", "Annalisa", "Shiva", "Mahmood", "Geolier", "Alfa"};

            string[] canzoni = new string[30]
            {
            "I tuoi particolari", "Due Vite", "Abissale", "Cenere", "Zitti e Buoni",
            "BAGNO A MEZZANOTTE", "Sinceramente", "Marea", "Piango in discoteca", "La genesi del tuo colore",
            "Farfalle", "Parole dette male", "Cheyenne", "Bellissima <3", "Per un milione",
            "Insuperabile", "È sempre bello", "Magnifico", "Ostia Lido", "Rolls Royce",
            "Rubami la notte", "Fiamme negli occhi", "Musica leggerissima", "Tikibombom", "Soldi",
            "Mon Amour", "Auto blu", "Tesla", "I P' ME, TU P' TE", "Correre"
            };
            //stampa_Sanremo(cantanti, canzoni);
            //n17(cantanti, canzoni);
            ordina_cantanti(cantanti, canzoni);
            //n18(cantanti, canzoni);
            //n19(cantanti);
            stampa_Sanremo(cantanti, canzoni, false);
            //n20(cantanti, canzoni);
            n22(cantanti, canzoni);
            Console.ReadKey();
        }

        private static void n22(string[] cantanti, string[] canzoni)
        {
            int[] punt = new int[cantanti.Length];
            string key = cantanti[0];
            int cont = 1;
            int j = 0;
            for (int i = 1; i < cantanti.Length; i++)
            {
                if (key == cantanti[i])
                {
                    punt[i] = rnd.Next(1, 100);
                    cont++;
                }
                else
                {
                    cont = 1;
                    key = cantanti[i];
                }
            }
            ordinedecrescentepunt(cantanti, canzoni, punt);

        }

        private static void ordinedecrescentepunt(string[] cantanti, string[] canzoni, int[] punt)
        {
            int posmin;
            int aus;
            string sybau;
            for (int i = 0; i <= punt.Length - 2; i++)
            {
                posmin = i;
                for (int j = i + 1; j <= punt.Length - 1; j++)
                {
                    if (punt[posmin] <= punt[j])
                        posmin = j;
                }
                if (posmin != i)
                {
                    aus = punt[i];
                    punt[i] = punt[posmin];
                    punt[posmin] = aus;
                    sybau = cantanti[i];
                    cantanti[i] = cantanti[posmin];
                    cantanti[posmin] = sybau;
                    sybau = canzoni[i];
                    canzoni[i] = canzoni[posmin];
                    canzoni[posmin] = sybau;
                }
            }
            stampa_hitparade(cantanti, canzoni, punt);
        }

        private static void stampa_hitparade(string[] cantanti, string[] canzoni, int[] punt)
        {
            for (int i = 0; i < canzoni.Length; i++)
            {
                Console.WriteLine($"{cantanti[i].PadRight(20)} - {canzoni[i].PadRight(20)} - {punt[i]}");
            }
        }

        private static void n20(string[] cantanti, string[] canzoni)
        {
            string[] singers = new string[cantanti.Length];
            int j = 0;
            int[] songs = new int[cantanti.Length];
            int k = 0;
            string key = cantanti[0];
            int cont = 1;
            for(int i = 1; i < cantanti.Length; i++)
            {
                if(key == cantanti[i])
                {
                    cont++;
                }
                else
                {
                    singers[j++] = key;
                    songs[k++] = cont;
                    cont = 1;
                    key = cantanti[i];
                }
            }
            singers[j++] = cantanti[cantanti.Length-1];
            songs[k++] = cont;
            Array.Resize(ref singers, j);
            Array.Resize(ref songs, k);
            //for (int i = 0; i < singers.Length; i++)
                //Console.WriteLine($"{singers[i]}: {songs[i]}");
            ordinedecrescente(songs, singers);

        }

        private static void ordinedecrescente(int[] songs, string[] singers)
        {
            int posmin;
            int aus;
            string sybau;
            for (int i = 0; i <= songs.Length - 2; i++)
            {
                posmin = i;
                for (int j = i + 1; j <= songs.Length - 1; j++)
                {
                    if (songs[posmin] <= songs[j])
                        posmin = j;
                }
                if (posmin != i)
                {
                    aus = songs[i];
                    songs[i] = songs[posmin];
                    songs[posmin] = aus;
                    sybau = singers[i];
                    singers[i] = singers[posmin];
                    singers[posmin] = sybau;
                }
            }
            stampa_decrescente(singers, songs);
        }

        private static void stampa_decrescente(string[] singers, int[] songs)
        {
            for (int i = 0; i < songs.Length; i++)
            {
                Console.WriteLine($"{singers[i].PadRight(20)} - {songs[i]}");
            }
        }

        private static void n19(string[] cantanti)
        {
            Console.Write("Inserisci il cantante: ");
            string singer = Console.ReadLine();
            int cont = 0;
            for (int i = 0; i < cantanti.Length; i++)
            {
                if(singer == cantanti[i])
                {
                    cont++;
                }
            }
            if (cont == 0)
                Console.WriteLine("Cantante non trovato");
            else
                Console.WriteLine($"{singer}: {cont} canzoni");
        }

        private static void n18(string[] cantanti, string[] canzoni)
        {
            Console.Write("Inserisci il cantante: ");
            string singer = Console.ReadLine();
            int i = 0;
            bool trovato = false;
            bool superato = false;
            while (!superato && i <= cantanti.Length - 1)
            {
                if (cantanti[i] == singer)
                {
                    Console.WriteLine($"{cantanti[i].PadRight(20)} - {canzoni[i]}");
                    trovato = true;
                    i++;
                }
                else
                {
                    if (cantanti[i].CompareTo(singer) > 0)
                    {
                        superato = true;
                    }
                    else
                        i++;
                }
            }
            if (!trovato)
                Console.WriteLine("Non trovato");
        }

        private static void ordina_cantanti(string[] cantanti, string[] canzoni)
        {
            int posmin;
            string aus;
            string sybau;
            for (int i = 0; i <= cantanti.Length - 2; i++)
            {
                posmin = i;
                for (int j = i + 1; j <= cantanti.Length - 1; j++)
                {
                    if (cantanti[posmin].CompareTo(cantanti[j]) > 0)
                        posmin = j;
                }
                if (posmin != i)
                {
                    aus = cantanti[i];
                    cantanti[i] = cantanti[posmin];
                    cantanti[posmin] = aus;
                    sybau = canzoni[i];
                    canzoni[i] = canzoni[posmin];
                    canzoni[posmin] = sybau;
                }
            }
            stampa_Sanremo(cantanti, canzoni, false);
        }

        private static void n17(string[] cantanti, string[] canzoni)
        {
            Console.Write("Inserisci il cantante: ");
            string singer = Console.ReadLine();
            bool trovato = false;
            for (int i = 0; i < cantanti.Length; i++)
            {
                if (cantanti[i] == singer)
                {
                    trovato = true;
                    Console.WriteLine("Cantante trovato");
                }
            }
            if (!trovato)
                Console.WriteLine("Non trovato");
        }

        private static void stampa_Sanremo(string[] cantanti, string[] canzoni, bool decrescente)
        {
            if(!decrescente)
            for (int i = 0; i < cantanti.Length; i++)
            {
                Console.WriteLine($"{cantanti[i].PadRight(20)} - {canzoni[i]}");
            }
        }
    }
}
