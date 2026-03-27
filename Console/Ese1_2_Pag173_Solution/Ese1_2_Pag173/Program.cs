using System;

namespace Ese1_2_Pag173
{
    struct Libro
    {
        public string CodiceLibro;
        public string Titolo;
        public string Autore;
        public string CasaEditrice;
        public int Prezzo;
    }

    class Program
    {
        static void Main()
        {
            int n = InserisciIntero("Inserisci il numero dei libri: ");
            Libro[] v = new Libro[n];

            CaricaVettore(v);
            StampaVettore(v);

            ES1(v);
            ES2(v);

            Console.ReadLine();
        }

        static int InserisciIntero(string messaggio)
        {
            int x;
            do
            {
                Console.Write(messaggio);
            } while (!int.TryParse(Console.ReadLine(), out x));
            return x;
        }

        static void CaricaVettore(Libro[] v)
        {
            for (int i = 0; i < v.Length; i++)
            {
                Console.WriteLine($"\nLibro {i + 1}");

                Console.Write("Codice libro: ");
                v[i].CodiceLibro = Console.ReadLine();

                Console.Write("Titolo: ");
                v[i].Titolo = Console.ReadLine();

                Console.Write("Autore: ");
                v[i].Autore = Console.ReadLine();

                Console.Write("Casa editrice: ");
                v[i].CasaEditrice = Console.ReadLine();

                v[i].Prezzo = InserisciIntero("Prezzo: ");
            }
        }

        static void StampaVettore(Libro[] v)
        {
            Console.WriteLine("\nELENCO LIBRI:");
            foreach (Libro l in v)
            {
                Console.WriteLine($"{l.Titolo} - {l.Autore} - {l.CasaEditrice} - {l.Prezzo}€");
            }
        }

        static void ES1(Libro[] v)
        {
            int cont = 0;

            Console.Write("\nInserisci il nome dell'autore: ");
            string autore = Console.ReadLine();

            for (int i = 0; i < v.Length; i++)
            {
                if (v[i].Autore == autore)
                {
                    cont++;
                }
            }

            Console.WriteLine($"Il numero di libri scritti da {autore} è {cont}");
        }

        static void ES2(Libro[] v)
        {
            int max = int.MinValue;
            string maxAutore = "";

            for (int i = 0; i < v.Length; i++)
            {
                int cont = 0;

                for (int j = 0; j < v.Length; j++)
                {
                    if (v[i].Autore == v[j].Autore)
                    {
                        cont++;
                    }
                }

                if (cont > max)
                {
                    max = cont;
                    maxAutore = v[i].Autore;
                }
            }

            Console.WriteLine($"L'autore con il maggior numero di libri è {maxAutore} con {max} libri");
        }
    }
}
