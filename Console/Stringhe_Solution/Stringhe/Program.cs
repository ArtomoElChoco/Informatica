using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Stringhe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string s = "Salve classe 3 Inf. B!";
            Console.WriteLine(s);

            // 1) Length
            int lunghezzastringa = s.Length;
            Console.WriteLine("La stringa è lunga: " + lunghezzastringa);

            // 2) trasformazione maiuscolo e minuscolo
            string sMinuscola = s.ToLower();
            string sMaiuscola = s.ToUpper();
            Console.WriteLine($"{sMinuscola}\n{sMaiuscola}");

            // 3) Estrarre parti della stringa
            string parolaClasse = s.Substring(6, 6); //Primo parametro è la posizione in base 0,
                                                     //secondo parametro il numero di caratteri estratti
            Console.WriteLine(parolaClasse);

            // 4) Verificare occorrenza nella stringa
            string parolaDaCercare = "Scuola";
            if (s.Contains(parolaDaCercare))
            {
                Console.WriteLine($"{s} contiene la parola {parolaDaCercare}");
            }
            else
            {
                Console.WriteLine($"{s} non contiene la parola {parolaDaCercare}");
            }

            // 5) Rimpiazzare parti della stringa
            string sDaCercare = "classe";
            string sNuova = "Scolaresca";
            // NB: Il risultato del REPLACE va assegnato!
            s = s.Replace(sDaCercare, sNuova);
            Console.WriteLine(s);

            // 6) Togliere gli spazi all'inizio e alla fine della stringa
            Console.WriteLine(s.Trim());  //Non cambia nulla perchè non ho spazi iniziali o finali
            string sConSpazi = "    Prova a togliermi spazi     ";
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.WriteLine($"{sConSpazi.Trim()}\n{sConSpazi}");
            //Console.WriteLine($"{sConSpazi.Trim()}\n{sConSpazi}");
            Console.ResetColor();

            // 7) Separare la stringa in un array
            //string[] risultatoSeparazione = s.Split(' '); // separo per spazio, quindi isolo ogni parola separata dallo spazio
            string[] risultatoSeparazione = sConSpazi.Split(' '); // separo per spazio, quindi isolo ogni parola separata dallo spazio
            Console.WriteLine("Lunghezza array: " + risultatoSeparazione.Length);
            for (int i = 0; i < risultatoSeparazione.Length; i++)
            {
                Console.WriteLine(risultatoSeparazione[i]);
            }

            // 8) Trovare la posizione di una sottostringa nella stringa
            int posCar3DaInizio = s.IndexOf('a'); //Parte con l'indice dall'inizio
            int posCar3DaFine = s.LastIndexOf('a'); //Parte con l'indice dalla fine
            Console.WriteLine($"Da inizio { posCar3DaInizio}");
            Console.WriteLine($"Da fine {posCar3DaFine}");

            // 9) Controllare se una stringa inizia o finisce con una certa sottostringa
            if (s.StartsWith("Salve"))
            {
                Console.WriteLine("La stringa comincia con Salve");
            }
            if (s.EndsWith("Barbero"))
            {
                Console.WriteLine("La stringa termina con Barbero");
            }
            else
            {
                Console.WriteLine("La string NON termina con Barbero");
            }

            // 10) Unire un array di stringhe in una stringa unica (contrario della Split)
            string[] words = { "Hello", "World,", "how", "are", "you?" };
            string risultatoUnione = string.Join(" ", words); //Nei parametri metto prima il separatore, cioè come verranno separate le parole,
                                                              //nel secondo parametro metto la stringa
            Console.WriteLine(risultatoUnione);

            /*Console.Write("Inserisci una stringa: ");
            string es1 = Console.ReadLine().ToLower();
            int cont = 0;
            for(int i = 0; i < es1.Length; i++)
            {
                if ("aeiou".Contains(es1[i]))
                {
                    cont++;
                }
            }
            Console.WriteLine(cont);

            Console.Write("Inserisci una stringa: ");
            es1 = Console.ReadLine();
            int cont1 = 0;
            Console.Write("Inserisci una stringa: ");
            string es2 = Console.ReadLine();
            int cont2 = 0;
            for (int i = 0; i < es1.Length; i++)
            {
                if ("aeiou".Contains(es1.ToLower()[i]))
                {
                    cont1++;
                }
            }
            Console.WriteLine(cont1);
            for (int i = 0; i < es2.Length; i++)
            {
                if ("aeiou".Contains(es2.ToLower()[i]))
                {
                    cont2++;
                }
            }
            Console.WriteLine(cont2);
            if(cont1 > cont2)
            {
                Console.WriteLine($"La frase con maggior numero di vocali è: {es1}");
            }
            else{
                Console.WriteLine($"La frase con maggior numero di vocali è: {es2}");
            }

            Console.Write("Inserisci la frase: ");
            string es4 = Console.ReadLine();
            string es3 = "";
            for(int i = es4.Length-1; i >= 0; i--)
            {
                es3 += es4[i];
            }
            Console.WriteLine(es3);

            string s1 = "34204";
            string s2 = string.Empty; //Uguale a mettere s = "";
            int n;
            for(int i = 0; i < s1.Length; i++)
            {
                n = Convert.ToInt32(s1[i]) - 48; //Metto per via della tabella ASCII
                for(int j = 1; j <= n; j++)
                {
                    s2 += s1[i];
                }
            }
            Console.WriteLine(s2);

            string s1 = "Pippo";
            string Nuova = string.Empty;
            for(int i = 0; i < s1.Length; i++)
            {
                if ("aeiouàèéùò".Contains(s1[i]))
                    Nuova = Nuova + s1[i] + s1[i];
                else
                    Nuova = Nuova + s1[i];
            }
            Console.WriteLine(Nuova);

            string s1 = "Pippo";
            string Nuova = string.Empty;
            for (int i = 0; i < s1.Length; i++)
            {
                if (!"aeiouàèéùò".Contains(s1[i]))
                    Nuova = Nuova + s1[i];
            }
            Console.WriteLine(Nuova);*/

            //Data stringa 345 ottenere 3+4+5 = 12

            string s1 = "345";
            int n = 0;
            for (int i = 0; i < s1.Length; i++)
            {
                Console.Write($"{s1[i]}+");
                n = n + Convert.ToInt32(s1[i]) - 48; //Metto per via della tabella ASCII
            }
            Console.WriteLine(n);


            Console.ReadKey();
        }
    }
}
