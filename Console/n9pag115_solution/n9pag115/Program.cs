using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace n9pag115
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] studenti = new string[40]
{
    "Mario", "Luca", "Giulia", "Sara", "Paolo", "Anna", "Marco", "Elena",
    "Giorgio", "Francesca", "Stefano", "Chiara", "Davide", "Silvia", "Andrea", "Valentina",
    "Pietro", "Alice", "Simone", "Martina", "Daniele", "Marta", "Fabio", "Ilaria",
    "Roberto", "Serena", "Alessio", "Beatrice", "Riccardo", "Laura", "Federico", "Claudia",
    "Matteo", "Nicole", "Tommaso", "Veronica", "Emanuele", "Camilla", "Alberto", "Rosa"
};

            string[] citta = new string[40]
            {
    "Roma", "Milano", "Roma", "Napoli", "Torino", "Milano", "Roma", "Bologna",
    "Firenze", "Napoli", "Roma", "Genova", "Milano", "Roma", "Bologna", "Torino",
    "Milano", "Roma", "Napoli", "Milano", "Roma", "Genova", "Roma", "Bologna",
    "Torino", "Milano", "Roma", "Napoli", "Firenze", "Roma", "Torino", "Milano",
    "Roma", "Bologna", "Roma", "Genova", "Milano", "Roma", "Napoli", "Roma"
            };
    stampa_elenco(studenti,citta);
            ordinacittà(studenti, citta);
            //contstudenticitta(citta);
            //contapercitta(citta);
            cercacitta_piustudenti(citta);
            Console.ReadKey();
        }

        private static void cercacitta_piustudenti(string[] citta)
        {
            //Cerco la citta con i più studenti
            int cont = 1;
            int max = 0;
            string maxCity = string.Empty;
            string key = citta[0];
            for (int i = 0; i < citta.Length; i++)
            {
                if (key == citta[i])
                {
                    cont++;
                }
                else
                {
                    if(cont > max)
                    {
                        max = cont;
                        maxCity = key;
                    }
                    key = citta[i];
                    cont = 1;
                }
            }
            if (cont > max)
            {
                max = cont;
                maxCity = key;
            }
            Console.WriteLine($"La città con più studenti è {maxCity} con {max} studenti");
        }

        private static void contapercitta(string[] citta)
        {
            int cont = 1;
            string key = citta[0];
            for (int i = 0; i < citta.Length; i++)
            {
                if(key == citta[i])
                {
                    cont++;
                }
                else
                {
                    Console.WriteLine($"{key}: {cont}");
                    key = citta[i];
                    cont = 1;
                }
            }
            Console.WriteLine($"{key}: {cont}");
        }

        private static void contstudenticitta(string[] citta)
        {
            Console.Write("Inserisci la città: ");
            int cont = 0;
            string city = Console.ReadLine();
            int i = 0;
            bool trovato = false;
            bool superato = false;
            while (!superato && i <= citta.Length-1)
            {
                if (citta[i] == city)
                {
                    trovato = true;
                    cont++;
                    i++;
                }
                else
                {
                    if (citta[i].CompareTo(city) > 0)
                    {
                        superato = true;
                    }
                    else
                        i++;
                }
            }
            if (trovato)
            {
                Console.WriteLine($"{city}: {cont}");
            }
            else
                Console.WriteLine("Non trovato");
        }

        private static void ordinacittà(string[] studenti, string[] citta)
        {
            int posmin;
            string aus;
            string sybau;
            for(int i = 0; i <= citta.Length-2; i++)
            {
                posmin = i;
                for(int j = i+1; j <= citta.Length-1; j++)
                {
                    if (citta[posmin].CompareTo(citta[j]) > 0)
                        posmin = j;
                }
                if(posmin != i)
                {
                    aus = citta[i];
                    citta[i] = citta[posmin];
                    citta[posmin] = aus;
                    sybau = studenti[i];
                    studenti[i] = studenti[posmin];
                    studenti[posmin] = sybau;
                }
            }
            stampa_elenco(studenti, citta);
        }

        private static void stampa_elenco(string[] studenti, string[] citta)
        {
            Console.WriteLine("Studente".PadRight(17) + "Città");
            Console.WriteLine(new string('-', 25));

            for (int i = 0; i < studenti.Length; i++)
            {
                Console.WriteLine($"{studenti[i].PadRight(15)}  {citta[i]}");
            }
            
        }
    }
}
