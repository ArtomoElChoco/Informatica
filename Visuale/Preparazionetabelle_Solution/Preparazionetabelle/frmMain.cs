using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Preparazionetabelle
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void dgvStudenti_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {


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
            CompilaStudenti(datiStudenti, studenti);
            CompilaValutazioni(datiValutazioni, valutazioni);

            int c_studenti = datiStudenti[0].Split(' ').Length;
            int c_voti = datiValutazioni[0].Split(' ').Length + 1;

            SettaStudenti(dgvStudenti, datiStudenti.Length, c_studenti);
            SettaValutazioni(dgvValutazioni, datiValutazioni.Length, c_voti);
            CompilaDgvStudenti(dgvStudenti, studenti);
            CompilaDgvValutazioni(dgvValutazioni, valutazioni);

            PopolaCmb(cmbStudenti, studenti);
        }

        private void PopolaCmb(ComboBox cmbStudenti, studente[] studenti)
        {
            for (int i = 0; i < studenti.Length; i++)
                cmbStudenti.Items.Add(studenti[i].cognome + " " + studenti[i].nome);
        }

        private void CompilaDgvValutazioni(DataGridView dgv, valutazione[] valutazioni)
        {
            IntestaTabella(dgv, "PROG,VOTO,MATERIA,MATR");
            for(int i = 0; i < valutazioni.Length; i++)
            {
                dgv.Rows[i].Cells[0].Value = valutazioni[i].progr;
                dgv.Rows[i].Cells[1].Value = valutazioni[i].voto;
                dgv.Rows[i].Cells[2].Value = valutazioni[i].materia;
                dgv.Rows[i].Cells[3].Value = valutazioni[i].matr;
            }
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void IntestaTabella(DataGridView dgv, string v)
        {
            string[] msg = v.Split(',');
            for(int i = 0; i < msg.Length; i++)
                dgv.Columns[i].HeaderText = msg[i];
        }

        private void CompilaDgvStudenti(DataGridView dgv, studente[] studenti)
        {
            IntestaTabella(dgv, "MATR,COGNOME,NOME,CLASSE");
            for(int i = 0; i < studenti.Length; i++)
            {
                dgv.Rows[i].Cells[0].Value = studenti[i].matr;
                dgv.Rows[i].Cells[1].Value = studenti[i].cognome;
                dgv.Rows[i].Cells[2].Value = studenti[i].nome;
                dgv.Rows[i].Cells[3].Value = studenti[i].classe;
            }
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void SettaValutazioni(DataGridView dgv, int r, int c)
        {
            dgv.RowCount = r;
            dgv.ColumnCount = c;
            dgv.RowHeadersVisible = false;
        }

        private void SettaStudenti(DataGridView dgv, int r, int c)
        {
            dgv.RowCount = r;
            dgv.ColumnCount = c;
            dgv.RowHeadersVisible = false;
        }

        private void CompilaValutazioni(string[] datiValutazioni, valutazione[] valutazioni)
        {
            string[] dati;
            for(int i = 0; i < datiValutazioni.Length; i++)
            {
                dati = datiValutazioni[i].Split(' ');
                valutazioni[i].progr = i + 1;
                valutazioni[i].voto = Convert.ToInt32(dati[0]);
                valutazioni[i].materia = dati[1];
                valutazioni[i].matr = Convert.ToInt32(dati[2]);
            }
        }

        private void CompilaStudenti(string[] datiStudenti, studente[] studenti)
        {
            string[] dati;
            for(int i = 0; i < datiStudenti.Length; i++)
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
            string nom = cmbStudenti.Text;
            OrdinaValutazioniInBaseMatr(valutazioni);
            if (nom != "")
            {
                int matr = CercaMatricola(nom);
                CercaVoti(matr, valutazioni, nom);
            }
            else
                MessageBox.Show("Selezionare Studente");
        }

        private void CercaVoti(int matr, valutazione[] valutazioni, string nom)
        {
            int cont = 0;
            bool superato = false;
            int i = 0;
            while(!superato && i < valutazioni.Length)
            {
                if (valutazioni[i++].matr == matr)
                    cont++;
                else
                {
                    if (valutazioni[i].matr > matr)
                        superato = true;
                    else
                        i++;
                }
            }
            if(cont != 0)
                MessageBox.Show($"{nom} ha {cont} voti");
            else
                MessageBox.Show($"{nom} non ha voti");
        }

        private int CercaMatricola(string nom)
        {
            int i = 0;
            string student = studenti[i].cognome + " " + studenti[i].nome;
            while (nom != student)
            {
                i++;
                student = studenti[i].cognome + " " + studenti[i].nome;
            }
            return studenti[i].matr;
        }

        private void OrdinaValutazioniInBaseMatr(valutazione[] valutazioni)
        {
            int posmin;
            valutazione aus;
            for(int i = 0; i<= valutazioni.Length-2; i++)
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
    }
}
