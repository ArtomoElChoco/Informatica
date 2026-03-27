using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static GestioneTabellaStudenti.Program;

namespace GestioneTabellaStudenti
{
    public class ClsTabella
    {
        internal static void CaricaStudenti(string[] datiStudenti, studente[] studenti)
        {
            string[] dati;
            for (int i = 0; i < studenti.Length; i++)
            {
                dati = datiStudenti[i].Split(' ');
                studenti[i].matr = Convert.ToInt32(dati[0]);
                studenti[i].cognome = dati[1];
                studenti[i].nome = dati[2];
                studenti[i].classe = dati[3];
            }
        }

        internal static void CaricaValutazioni(valutazione[] valutazioni, string[] datiValutazioni)
        {
            string[] dati;
            for (int i = 0; i < valutazioni.Length; i++)
            {
                dati = datiValutazioni[i].Split(' ');
                valutazioni[i].progr = i + 1;
                valutazioni[i].voto = Convert.ToInt32(dati[0]);
                valutazioni[i].materia = dati[1];
                valutazioni[i].matr = Convert.ToInt32(dati[2]);
            }
        }

        internal static void CercaStudentiClasse(studente[] studenti)
        {
            Console.Write("Inserisci la classe: ");
            string classe = Console.ReadLine().ToLower();
            bool trovato = false;
            bool superato = false;
            int i = 0;
            while (!superato && i <= studenti.Length-1)
            {
                if (studenti[i].classe.ToLower() == classe)
                {
                    Console.WriteLine(studenti[i].matr.ToString().PadRight(6) + studenti[i].cognome.PadRight(12) + studenti[i].nome.PadRight(12) + studenti[i].classe);
                    trovato = true;
                    i++;
                }
                else
                {
                    if (studenti[i].classe.ToLower().CompareTo(classe) > 0)
                        superato = true;
                    else
                        i++;
                }
            }
            if (!trovato)
                Console.WriteLine("Studente non trovato!q");
        }

        internal static void ContaStudentiPerOgniClasse(studente[] studenti)
        {
            string key = studenti[0].classe;
            int cont = 1;
            for (int i = 1; i < studenti.Length; i++)
            {
                if (studenti[i].classe == key)
                {
                    cont++;
                    i++;
                }
                else
                {
                    Console.WriteLine($"Nella classe {key} ci sono {cont} studenti");
                    cont = 1;
                    key = studenti[i].classe;
                }
            }
            Console.WriteLine($"Nella classe {key} ci sono {cont} studenti");
        }

        internal static void OrdinaStudentiClasse(studente[] studenti)
        {
            int n = studenti.Length;
            int posmin;
            studente aus;
            for (int i = 0; i <= n - 2; i++)
            {
                posmin = i;
                for (int j = i + 1; j <= n - 1; j++)
                {
                    if (studenti[posmin].classe.CompareTo(studenti[j].classe) > 0)
                        posmin = j;
                }
                if (posmin != i)
                {
                    aus = studenti[i];
                    studenti[i] = studenti[posmin];
                    studenti[posmin] = aus;
                }
            }
        }

        internal static void OrdinaStudentiCognome(studente[] studenti)
        {
            int n = studenti.Length;
            int posmin;
            studente aus;
            for (int i = 0; i <= n-2; i++)
            {
                posmin = i;
                for (int j = i+1; j <= n-1; j++)
                {
                    if (studenti[posmin].cognome.CompareTo(studenti[j].cognome) > 0)
                        posmin = j;
                }
                if(posmin != i)
                {
                    aus = studenti[i];
                    studenti[i] = studenti[posmin];
                    studenti[posmin] = aus;
                }
            }
        }

        internal static void StampaStudenti(studente[] studenti)
        {
            Console.Clear();
            Console.WriteLine("MATR".PadRight(6) + "NOME".PadRight(12) + "NOME".PadRight(12) + "CLASSE");
            Console.WriteLine();
            for (int i = 0; i < studenti.Length; i++)
            {
                Console.WriteLine(studenti[i].matr.ToString().PadRight(6) + studenti[i].cognome.PadRight(12) + studenti[i].nome.PadRight(12) + studenti[i].classe);
            }
        }

        internal static void StampaValutazioni(valutazione[] valutazioni)
        {
            Console.WriteLine("PROGR".PadRight(6) + "VOTO".PadRight(12) + "MATERIA".PadRight(12) + "MATR");
            Console.WriteLine();
            for (int i = 0; i < valutazioni.Length; i++)
            {
                Console.WriteLine(valutazioni[i].progr.ToString().PadRight(6) + valutazioni[i].voto.ToString().PadRight(12) + valutazioni[i].materia.PadRight(12) + valutazioni[i].matr);
            }
        }

        internal static void VotiEMediaStudente1(studente[] studenti, valutazione[] valutazioni)
        {
            // SENZA OTTIMIZZAZIONE
            Console.Write("Inserisci cognome studente: ");
            string co = Console.ReadLine();
            int matr = CercaMatricolaStudente(studenti, co);
            if (matr == -1)
                Console.WriteLine("Studente non trovato");
            else
                CercaValutazioneStudente(valutazioni, matr);
        }

        private static void CercaValutazioneStudente(valutazione[] valutazioni, int matr)
        {
            double somma = 0;
            int cont = 0;
            for(int i = 0; i < valutazioni.Length; i++)
                if (valutazioni[i].matr == matr)
                {
                    cont++;
                    somma += valutazioni[i].voto;
                    Console.WriteLine(valutazioni[i].progr.ToString().PadRight(6) + valutazioni[i].voto.ToString().PadRight(12) + valutazioni[i].materia.PadRight(12) + valutazioni[i].matr);
                }
            if (somma == 0)
                Console.WriteLine("Lo studente non ha voti");
            else
                Console.WriteLine($"La media è: {(somma / cont).ToString("f2")}");
        }

        private static int CercaMatricolaStudente(studente[] studenti, string co)
        {
            int i = 0;
            while (i < studenti.Length && studenti[i].cognome != co)
                i++;
            return studenti[i].cognome == co ? studenti[i].matr : -1;
        }

        internal static void VotiEMediaStudente2(studente[] studenti, valutazione[] valutazioni)
        {
            // Ordino la tabella delle valutazioni in base al campo matricola
            OrdinaValutazioniMatricola(valutazioni);
            StampaValutazioni(valutazioni);
            Console.Write("Inserisci cognome studente: ");
            string co = Console.ReadLine();
            int matr = CercaMatricolaStudente(studenti, co);
            if (matr == -1)
                Console.WriteLine("Studente non trovato");
            else
                CercaValutazioniStudenteOttimizzata(valutazioni, matr);
        }

        private static void CercaValutazioniStudenteOttimizzata(valutazione[] valutazioni, int matr)
        {
            int i = 0;
            double somma = 0;
            int cont = 0;
            bool superato = false;
            while(!superato && i < valutazioni.Length)
            {
                if (valutazioni[i].matr == matr)
                {
                    Console.WriteLine(valutazioni[i].progr.ToString().PadRight(6) + valutazioni[i].voto.ToString().PadRight(12) + valutazioni[i].materia.PadRight(12) + valutazioni[i].matr);
                    somma += valutazioni[i].voto;
                    cont++;
                    i++;
                }
                else if (valutazioni[i].matr > matr) // Ho rotto la chiave
                    superato = true;
                else
                    i++;
            }
            if (somma == 0)
                Console.WriteLine("Lo studente non ha voti");
            else
                Console.WriteLine($"La media è: {(somma / cont).ToString("f2")}");
        }

        private static void OrdinaValutazioniMatricola(valutazione[] valutazioni)
        {
            int n = valutazioni.Length;
            int posmin;
            valutazione aus;
            for (int i = 0; i <= n - 2; i++)
            {
                posmin = i;
                for (int j = i + 1; j <= n - 1; j++)
                {
                    if (valutazioni[posmin].matr > valutazioni[j].matr)
                        posmin = j;
                }
                if (posmin != i)
                {
                    aus = valutazioni[i];
                    valutazioni[i] = valutazioni[posmin];
                    valutazioni[posmin] = aus;
                }
            }
        }

        internal static void ContaValutazioniPerOgniStudente(studente[] studenti, valutazione[] valutazioni)
        {
            // Partiamo ad analizzare la tabella delle valutazioni
            OrdinaValutazioniMatricola(valutazioni);
            int cont = 1;
            int key = valutazioni[0].matr;
            int n = valutazioni.Length;
            string nominativo = "";
            for(int i = 1; i < n; i++)
            {
                if (valutazioni[i].matr == key)
                    cont++;
                else // rompo la chiave
                {
                    nominativo = CercaStudente(studenti, key);
                    Console.WriteLine($"Lo studente {nominativo}: {cont} voti");
                    cont = 1;
                    key = valutazioni[i].matr;
                }
            }
            Console.WriteLine($"Lo studente {nominativo}: {cont} voti");
        }

        private static string CercaStudente(studente[] studenti, int key)
        {
            // Suppongo che tra le tabelle studenti e valutazioni ci sia applicata l'integrità referenziale!! (pag 220)
            int i = 0;
            while (studenti[i].matr != key)
                i++;
            return studenti[i].cognome + " " + studenti[i].nome;
        }
    }
}
