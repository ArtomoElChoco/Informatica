using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using static Tabelle_Visuale.frmMain;

namespace Tabelle_Visuale
{
    public class clsTabelle
    {
        public static void caricaStudenti(frmMain.studente[] studenti, string[] datiStudenti)
        {
            string[] dati; //vettore di appoggio
            for (int i = 0; i < studenti.Length; i++)
            {
                dati = datiStudenti[i].Split(' ');
                studenti[i].matr = Convert.ToInt32(dati[0]);
                studenti[i].cognome = dati[1];
                studenti[i].nome = dati[2];
                studenti[i].classe = dati[3];
            }
        }

        public static void caricaValutazioni(frmMain.valutazione[] valutazioni, string[] datiValutazioni)
        {
            string[] dati; //vettore di appoggio
            for (int i = 0; i < valutazioni.Length; i++)
            {
                dati = datiValutazioni[i].Split(' ');
                valutazioni[i].progr = i + 1;
                valutazioni[i].voto = Convert.ToInt32(dati[0]);
                valutazioni[i].materia = dati[1];
                valutazioni[i].matr = Convert.ToInt32(dati[2]);
            }
        }

        public static int cercaMatricolaNominativo(frmMain.studente[] studenti, string nominativo)
        {
            //N.B. il nominativo esiste sicuramente in tabella
            int i = 0;
            string attuale = studenti[0].cognome + " " + studenti[0].nome;
            while (attuale != nominativo)
            {
                i++;
                attuale = studenti[i].cognome + " " + studenti[i].nome;
            }
            return studenti[i].matr;
        }

        public static void cercaValutazioniStudenteNonOttimizzato(frmMain.valutazione[] valutazioni, int matr, System.Windows.Forms.ListBox lsb)
        {
            for (int i = 0; i < valutazioni.Length; i++)
                if (valutazioni[i].matr == matr)
                    lsb.Items.Add(valutazioni[i].materia+" " + valutazioni[i].voto);
        }

        public static void cercaValutazioniStudenteOttimizzato(valutazione[] valutazioni, int matr, ListBox lsb)
        {
            //ordinare + rottura
            ordinaValutazioniInBaseMatricola(valutazioni);
            int i = 0;
            bool superato = false;
            while (!superato && i <= valutazioni.Length - 1)
            {
                if (valutazioni[i].matr == matr)
                {
                    lsb.Items.Add(valutazioni[i].progr.ToString().PadRight(6) +
                    valutazioni[i].voto.ToString().PadRight(6) +
                    valutazioni[i].materia.PadRight(12) +
                    valutazioni[i].matr.ToString());
                    i++;
                }
                else
                {
                    if (valutazioni[i].matr > matr)//ho rotto la chiave
                        superato = true;
                    else
                        i++;
                }
            }
            if (lsb.Items.Count != 0)
                lsb.Visible = true;
        }


        public static void ordinaValutazioniInBaseMatricola(valutazione[] valutazioni)
        {
            //selection sort
            int n = valutazioni.Length;
            int posmin;
            frmMain.valutazione aus; //record di appoggio

            for (int i = 0; i <= n - 2; i++)
            {
                posmin = i;
                for (int j = i + 1; j <= n - 1; j++)
                    if (valutazioni[posmin].matr > valutazioni[j].matr)
                        posmin = j;
                if (posmin != i)
                {
                    aus = valutazioni[i];
                    valutazioni[i] = valutazioni[posmin];
                    valutazioni[posmin] = aus;
                }
            }
        }

        public static void ContaValutazioniPerOgniStudente(valutazione[] valutazioni, studente[] studenti)
        {
            int cont = 1;
            int key = valutazioni[0].matr;
            int n = valutazioni.Length;
            string nominativo;
            string output = "";
            for(int i = 0; i < n; i++)
            {
                if (valutazioni[i].matr == key)
                    cont++;
                else
                {
                    nominativo = CercaStudente(studenti, key);
                    output += $"{nominativo}: {cont} voti\n";
                    cont = 1;
                    key = valutazioni[i].matr;
                }
            }
            nominativo = CercaStudente(studenti, key);
            output += $"{nominativo}: {cont} voti\n";
            MessageBox.Show(output);
        }

        private static string CercaStudente(studente[] studenti, int key)
        {
            int i = 0;
            while (studenti[i].matr != key)
                i++;
            return studenti[i].cognome + " " + studenti[i].nome;

        }

        internal static void CercaMatricolaStudentiConVoti(valutazione[] valutazioni, int[] a)
        {
            int cont = 1;
            int key = valutazioni[0].matr;
            int n = valutazioni.Length;
            int j = 0;
            for (int i = 0; i < n; i++)
            {
                if (valutazioni[i].matr == key)
                    cont++;
                else
                {
                    a[j++] = key;
                    cont = 1;
                    key = valutazioni[i].matr;
                }
            }
            a[j++] = key;
            Array.Resize(ref a, j);
        }

        internal static void CercaStudentiSenzaVoti(studente[] studenti, int[] a)
        {
            string output = "";
            for(int i = 0; i < studenti.Length; i++)
            {
                if (!CercaMatricola(studenti[i].matr, a))
                    output += studenti[i].cognome + " " + studenti[i].nome + "\n";
            }
            if(output == "")
                MessageBox.Show("Tutti gli studenti hanno voti");
            else
                MessageBox.Show(output);
        }

        private static bool CercaMatricola(int matr, int[] a)
        {
            int i = 0;
            while (a[i] != matr && i < a.Length-1)
                i++;
            if (a[i] == matr)
                return true;
            else
                return false;
        }

        internal static void MediaMaxMin(valutazione[] valutazioni, studente[] studenti)
        {
            int cont = 1;
            int key = valutazioni[0].matr;
            int n = valutazioni.Length;
            double max = double.MinValue;
            double min = double.MaxValue;
            int matrMax = 0, matrMin = 0;
            double somma = valutazioni[0].voto;
            double media;
            for (int i = 0; i < n; i++)
            {
                if (valutazioni[i].matr == key)
                {
                    cont++;
                    somma += valutazioni[i].voto;
                }
                else
                {
                    media = somma / cont;
                    if(media > max)
                    {
                        max = media;
                        matrMax = key;
                    }
                    else if(media < min)
                    {
                        min = media;
                        matrMin = key;
                    }
                    somma = valutazioni[i].voto;
                    cont = 1;
                    key = valutazioni[i].matr;
                }
            }
            media = somma / cont;
            if (media > max)
            {
                max = media;
                matrMax = key;
            }
            else if (media < min)
            {
                min = media;
                matrMin = key;
            }
            string nominativo = CercaStudente(studenti, matrMax);
            MessageBox.Show($"Media Max: {max.ToString("F2")} --> {nominativo}");
            nominativo = CercaStudente(studenti, matrMin);
            MessageBox.Show($"Media Min: {min.ToString("F2")} --> {nominativo}");
        }

        internal static int CercaValutazioniMaterie(valutazione[] valutazioni, string materia)
        {
            ordinaValutazioniInBaseMateria(valutazioni);
            bool superato = false;
            int cont = 0;
            int i = 0;
            while(!superato && i < valutazioni.Length)
            {
                if (valutazioni[i].materia == materia)
                {
                    cont++;
                    i++;
                }
                else
                {
                    if (valutazioni[i].materia.CompareTo(materia) > 0)
                        superato = true;
                    else
                        i++;
                }
            }

            return cont;
        }

        public static void ordinaValutazioniInBaseMateria(valutazione[] valutazioni)
        {
            //selection sort
            int n = valutazioni.Length;
            int posmin;
            frmMain.valutazione aus; //record di appoggio

            for (int i = 0; i <= n - 2; i++)
            {
                posmin = i;
                for (int j = i + 1; j <= n - 1; j++)
                    if (valutazioni[posmin].materia.CompareTo(valutazioni[j].materia) > 0)
                        posmin = j;
                if (posmin != i)
                {
                    aus = valutazioni[i];
                    valutazioni[i] = valutazioni[posmin];
                    valutazioni[posmin] = aus;
                }
            }
        }

        internal static void ContraValutazioniPerOgniMateria(valutazione[] valutazioni)
        {
            int cont = 0;
            string key = valutazioni[0].materia;
            int n = valutazioni.Length;
            string output = "";
            for (int i = 0; i < n; i++)
            {
                if (valutazioni[i].materia == key)
                    cont++;
                else
                {
                    output += $"{key}: {cont} voti\n";
                    cont = 1;
                    key = valutazioni[i].materia;
                }
            }
            output += $"{key}: {cont} voti\n";
            MessageBox.Show(output);
        }

        internal static void CercaStudentiClassiSelezionate(studente[] studenti, string selezionate)
        {
            string[] v = selezionate.Split(',');
            int l = v.Length - 1;
            int cont = 0;
            string output = "";
            for(int i = 0; i < l; i++)
            {
                output += $"\nClasse {v[i]}: \n";
                for (int j = 0; j < studenti.Length; j++)
                    if (studenti[j].classe == v[i])
                        output += $"{studenti[j].cognome} {studenti[j].nome} \n";
                // output += "\n";
            }
            MessageBox.Show(output);
        }

        internal static void OrdinaValutazioniInBaseVoto(valutazione[] valutazioni)
        {
            int n = valutazioni.Length;
            int posmin;
            frmMain.valutazione aus; //record di appoggio

            for (int i = 0; i <= n - 2; i++)
            {
                posmin = i;
                for (int j = i + 1; j <= n - 1; j++)
                    if (valutazioni[posmin].voto > valutazioni[j].voto)
                        posmin = j;
                if (posmin != i)
                {
                    aus = valutazioni[i];
                    valutazioni[i] = valutazioni[posmin];
                    valutazioni[posmin] = aus;
                }
            } 
        }
        internal static void StalinSort(valutazione[] valutazioni)
        {
            int aus = valutazioni[0].voto;
            for(int i = 0; i < valutazioni.Length; i++)
            {
                if (valutazioni[i].voto < aus)
                    valutazioni[0].voto = 0;
            }
        }

        internal static void ContaVotiTraDueValori(studente[] studenti, valutazione[] valutazioni, decimal min, decimal max)
        {
            int i = 0;
            int cont = 0;
            bool superato = false;
            string s = "";
            while(!superato && i < valutazioni.Length)
            {
                if (valutazioni[i].voto >= min && valutazioni[i].voto <= max)
                {
                    cont++;
                    if (!s.Contains(valutazioni[i].matr.ToString()))
                        s += valutazioni[i].matr + ",";
                    i++;
                }
                else
                {
                    if (valutazioni[i].voto > max)
                        superato = true;
                    else
                        i++;
                }
            }
            MessageBox.Show($"I voti compresi tra {min} e {max} sono: {cont}");
            string[] v = s.Split(',');
            string nominativo = "";
            int matr;
            string output = "";
            for(i = 0; i < v.Length-1; i++)
            {
                matr = Convert.ToInt32(v[i]);
                nominativo += CercaStudente(studenti, matr);
                output += nominativo + "\n";
            }
            MessageBox.Show(output);
        }
    }
}
