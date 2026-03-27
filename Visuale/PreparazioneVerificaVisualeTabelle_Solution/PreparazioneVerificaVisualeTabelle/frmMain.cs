using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PreparazioneVerificaVisualeTabelle
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void dgvStudenti_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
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
            

            CaricaStudenti(datiStudenti, studenti);
            CaricaValutazioni(datiValutazioni, valutazioni);

            int c_studenti = datiStudenti[0].Split(' ').Length;
            SettaDgv(dgvStudenti, datiStudenti.Length, c_studenti);

            int c_valutazioni = datiValutazioni[0].Split(' ').Length;
            SettaDgv(dgvValutazioni, datiValutazioni.Length, c_valutazioni + 1);

            VisualizzaTabellaStudenti(dgvStudenti, studenti);
            VisualizzaTabellaValutazioni(dgvValutazioni, valutazioni);

            PopolaCmb(cmbStudente, studenti);
        }

        private void PopolaCmb(ComboBox cmbStudente, studente[] studenti)
        {
            for (int i = 0; i < studenti.Length; i++)
                cmbStudente.Items.Add(studenti[i].cognome + " " + studenti[i].nome);
        }

        private void VisualizzaTabellaValutazioni(DataGridView dgvValutazioni, valutazione[] valutazioni)
        {
            IntestaTabella(dgvValutazioni, "PROG,VOTO,MATERIA,MATR");
            for(int i = 0; i < valutazioni.Length; i++)
            {
                dgvValutazioni.Rows[i].Cells[0].Value = valutazioni[i].progr;
                dgvValutazioni.Rows[i].Cells[1].Value = valutazioni[i].voto;
                dgvValutazioni.Rows[i].Cells[2].Value = valutazioni[i].materia;
                dgvValutazioni.Rows[i].Cells[3].Value = valutazioni[i].matr;
            }
            dgvValutazioni.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void VisualizzaTabellaStudenti(DataGridView dgvStudenti, studente[] studenti)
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

        private void IntestaTabella(DataGridView dgvStudenti, string v)
        {
            string[] msg = v.Split(',');
            for (int i = 0; i < msg.Length; i++)
                dgvStudenti.Columns[i].HeaderText = msg[i];
        }

        private void SettaDgv(DataGridView dgv, int r, int c)
        {
            dgv.RowCount = r;
            dgv.ColumnCount = c;
            dgv.RowHeadersVisible = false;
        }

        private void CaricaValutazioni(string[] datiValutazioni, valutazione[] valutazioni)
        {
            string[] dati;
            for (int i = 0; i < datiValutazioni.Length; i++) {
                dati = datiValutazioni[i].Split(' ');
                valutazioni[i].progr = i + 1;
                valutazioni[i].voto = Convert.ToInt32(dati[0]);
                valutazioni[i].materia = dati[1];
                valutazioni[i].matr = Convert.ToInt32(dati[2]);
            }
        }

        private void CaricaStudenti(string[] datiStudenti, studente[] studenti)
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

        private void btnCercaValutazioniStudente_Click(object sender, EventArgs e)
        {
            if(cmbStudente.Text == "")
                MessageBox.Show("Inserire nome studente!");
            else
            {
                int matr = CercaNominativo(cmbStudente.Text, studenti);
                OrdinaValutazioniInBaseMatricola(valutazioni);
                CercaValutazioniStudente(matr, valutazioni);
            }
        }

        private void CercaValutazioniStudente(int matr, valutazione[] valutazioni)
        {
            string output = "";
            bool superato = false;
            int i = 0;
            int cont = 0;
            while(!superato && i < valutazioni.Length)
            {
                if (valutazioni[i].matr == matr)
                {
                    output += valutazioni[i].materia + ": " + valutazioni[i++].voto + "\n";
                    cont++;
                }
                else
                {
                    if (valutazioni[i].matr > matr)
                        superato = true;
                    else
                        i++;
                }
                    
            }
            if (output != "")
            {
                output += cont + " voti in totale";
                MessageBox.Show(output);
            }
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

        private int CercaNominativo(string text, studente[] studenti)
        {
            int i = 0;
            while (studenti[i].cognome + " " + studenti[i].nome != text)
                i++;
            return studenti[i].matr;
        }
    }
}
