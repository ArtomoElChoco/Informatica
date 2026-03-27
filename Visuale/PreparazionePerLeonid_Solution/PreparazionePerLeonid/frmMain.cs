using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PreparazionePerLeonid
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }
        public struct studente
        {
            public int matr; //chiave primaria
            public string cognome;
            public string nome;
            public string classe;
        }
        public struct valutazione
        {
            public int progr; //chiave primaria artificiale
            public int voto;
            public string materia;
            public int matr; //chiave esterna (pag.220)
        }
        static string[] datiStudenti = new string[]
                {"123 Cannella Marco 1A",
                 "234 Manova Stefania 2B",
                 "245 Tripi Vasco 1A",
                 "280 Picco Luca 2A",
                 "321 Soster Manuele 2A",
                 "380 Gallo Martina 2B",
                 "390 Racca Michele 1A",
                 "400 Barbero Alberto 2A",
                 "459 Azzolina Michele 1A",
                 "499 Sona Luigi 2B",
                 "500 Drago Alessia 2B",
                 "501 Cojocaru Mario 1A",
                 "550 Atanasov Alberto 2B",
                 "560 Bergese Mario 1A"};
        //dichiaro e istanzio la tabella studenti
        studente[] studenti = new studente[datiStudenti.Length];
        static string[] datiValutazioni = new string[]
                {"7 Fisica 550",
                 "3 Chimica 280",
                 "5 Matematica 501",
                 "8 Chimica 550",
                 "6 Chimica 321",
                 "5 Matematica 500",
                 "7 Matematica 400",
                 "3 Chimica 123",
                 "5 Chimica 123",
                 "7 Fisica 400",
                 "9 Chimica 280",
                 "5 Matematica 380",
                 "7 Fisica 550",
                 "3 Chimica 280",
                 "6 Matematica 501",
                 "8 Chimica 550",
                 "6 Chimica 321",
                 "5 Matematica 500",
                 "8 Matematica 400",
                 "2 Chimica 123",
                 "5 Chimica 123",
                 "7 Fisica 400",
                 "9 Chimica 280",
                 "7 Matematica 380"
                 };
        //dichiaro e istanzio la tabella valutazioni
        valutazione[] valutazioni = new valutazione[datiValutazioni.Length];

        private void frmMain_Load(object sender, EventArgs e)
        {
            CaricaStudenti(studenti, datiStudenti);
            CaricaValutazioni(valutazioni, datiValutazioni);

            int c_studenti = datiStudenti[0].Split(' ').Length;
            int c_valutazioni = datiValutazioni[0].Split(' ').Length + 1;
            SettaDgv(dgvStudenti, studenti.Length, c_studenti);
            SettaDgv(dgvValutazion, valutazioni.Length, c_valutazioni);
            RiemiDgvStudenti(dgvStudenti, studenti);
            RiemiDgvValutazioni(dgvValutazion, valutazioni);

            PopolaCmb(cmbStudenti, studenti);
        }

        private void PopolaCmb(ComboBox cmbStudenti, studente[] studenti)
        {
            for (int i = 0; i < studenti.Length; i++)
                cmbStudenti.Items.Add(studenti[i].cognome + " " + studenti[i].nome);
        }

        private void RiemiDgvStudenti(DataGridView dgvStudenti, studente[] studenti)
        {
            IntestaTabella(dgvStudenti, "MATR,COGNOME,NOME,CLASSE");
            for(int i = 0; i < studenti.Length; i++)
            {
                dgvStudenti.Rows[i].Cells[0].Value = studenti[i].matr;
                dgvStudenti.Rows[i].Cells[1].Value = studenti[i].cognome;
                dgvStudenti.Rows[i].Cells[2].Value = studenti[i].nome;
                dgvStudenti.Rows[i].Cells[3].Value = studenti[i].classe;
            }
            dgvStudenti.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void IntestaTabella(DataGridView dgv, string msg)
        {
            string[] dati = msg.Split(',');
            for(int i = 0; i < dati.Length; i++)
                dgv.Columns[i].HeaderText = dati[i];
        }

        private void RiemiDgvValutazioni(DataGridView dgvValutazion, valutazione[] valutazioni)
        {
            IntestaTabella(dgvValutazion, "PROG,VOTO,MATERIA,MATR");
            for (int i = 0; i < valutazioni.Length; i++)
            {
                dgvValutazion.Rows[i].Cells[0].Value = valutazioni[i].progr;
                dgvValutazion.Rows[i].Cells[1].Value = valutazioni[i].voto;
                dgvValutazion.Rows[i].Cells[2].Value = valutazioni[i].materia;
                dgvValutazion.Rows[i].Cells[3].Value = valutazioni[i].matr;
            }
            dgvValutazion.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void SettaDgv(DataGridView dgv, int r, int c)
        {
            dgv.RowCount = r;
            dgv.ColumnCount = c;
            dgv.RowHeadersVisible = false;
        }

        private void CaricaValutazioni(valutazione[] valutazioni, string[] datiValutazioni)
        {
            string[] dati;
            for(int i = 0; i < valutazioni.Length; i++)
            {
                dati = datiValutazioni[i].Split(' ');
                valutazioni[i].progr = i + 1;
                valutazioni[i].voto = Convert.ToInt32(dati[0]);
                valutazioni[i].materia = dati[1];
                valutazioni[i].matr = Convert.ToInt32(dati[2]);
            }
        }

        private void CaricaStudenti(studente[] studenti, string[] datiStudenti)
        {
            string[] dati;
            for(int i = 0; i < studenti.Length; i++)
            {
                dati = datiStudenti[i].Split(' ');
                studenti[i].matr = Convert.ToInt32(dati[0]);
                studenti[i].cognome = dati[1];
                studenti[i].nome = dati[2];
                studenti[i].classe = dati[3];
            }
        }

        private void btnCercaVotiStudente_Click(object sender, EventArgs e)
        {
            OrdinaValutazioniInBaseMatricola(valutazioni);
            if (cmbStudenti.Text != "")
                CercaVotiStudente(studenti, valutazioni, cmbStudenti.SelectedIndex);
            else
                MessageBox.Show("Selezionare studente!");
        }

        private void CercaVotiStudente(studente[] studenti, valutazione[] valutazioni, int k)
        {
            int matr = studenti[k].matr;
            string output = "";
            int i = 0;
            bool superato = false;
            while(!superato && i < valutazioni.Length)
            {
                if (valutazioni[i].matr == matr)
                {
                    output += $"{valutazioni[i].materia}: {valutazioni[i].voto}\n";
                    i++;
                }
                else
                {
                    if (valutazioni[i].matr > matr)
                        superato = true;
                    else
                        i++;
                }
            }
            if(output != "")
                MessageBox.Show(output);
            else
                MessageBox.Show("Studente non ha voti");
        }

        private void OrdinaValutazioniInBaseMatricola(valutazione[] valutazioni)
        {
            int posmin;
            valutazione aus;
            for(int i = 0; i <= valutazioni.Length - 2; i++)
            {
                posmin = i;
                for (int j = i + 1; j <= valutazioni.Length - 1; j++)
                    if (valutazioni[posmin].matr > valutazioni[j].matr)
                        posmin = j;
                if(posmin != i)
                {
                    aus = valutazioni[i];
                    valutazioni[i] = valutazioni[posmin];
                    valutazioni[posmin] = aus;
                }
            }
        }

        private void btnCercaStudentiClasse_Click(object sender, EventArgs e)
        {
            string classe = "";
            if (chk1A.Checked == true)
                classe += "1A,";
            if (chk2A.Checked == true)
                classe += "2A,";
            if (chk2B.Checked == true)
                classe += "2B,";
            CercaStudentiPerClasse(classe, studenti);
        }

        private void CercaStudentiPerClasse(string classe, studente[] studenti)
        {
            string[] dati = classe.Split(',');
            OrdinaStudentiInBaseClasse(studenti);
            string output = "";

            for(int i = 0; i < dati.Length-1; i++)
            {
                output += $"CLASSE {dati[i]}:\n";
                for (int j = 0; j < studenti.Length; j++)
                    if (studenti[j].classe == dati[i])
                        output += $"{studenti[j].cognome} {studenti[j].nome}\n";
                
            }
            MessageBox.Show(output);
        }

        private void OrdinaStudentiInBaseClasse(studente[] studenti)
        {
            int posmin;
            studente aus;
            for (int i = 0; i <= studenti.Length - 2; i++)
            {
                posmin = i;
                for (int j = i + 1; j <= studenti.Length - 1; j++)
                    if (studenti[posmin].classe.CompareTo(studenti[j].classe) > 0)
                        posmin = j;
                if (posmin != i)
                {
                    aus = studenti[i];
                    studenti[i] = studenti[posmin];
                    studenti[posmin] = aus;
                }
            }
        }
    }
}
