using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace Tabelle_Visuale
{
    public partial class frmMain : Form
    {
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
            public int cod;
        }
        public struct professore
        {
            public int cod;
            public string cognome;
        }

        static string[] datiProfessori = new string[]
        {
            "p1 Cravero",
            "p2 Servetti",
            "p3 Bono",
            "p4 Scaraffia"
        };
        professore[] professori = new professore[datiProfessori.Length];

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
                {"7 Fisica 550 p2",
                 "3 Chimica 280 p3",
                 "5 Matematica 501 p1",
                 "8 Chimica 550 p3",
                 "6 Chimica 321 p3",
                 "5 Matematica 500 p4",
                 "7 Matematica 400 p1",
                 "3 Chimica 123 p4",
                 "5 Chimica 123 p3",
                 "7 Fisica 400 p2",
                 "9 Chimica 280 p3",
                 "5 Matematica 380 p1",
                 "7 Fisica 550 p3",
                 "3 Chimica 280 p1",
                 "6 Matematica 501 p2",
                 "8 Chimica 550 p4",
                 "6 Chimica 321 p3",
                 "5 Matematica 500 p3",
                 "8 Matematica 400 p1",
                 "2 Chimica 123 p4",
                 "5 Chimica 123 p3",
                 "7 Fisica 400 p3",
                 "9 Chimica 280 p2",
                 "7 Matematica 380 p2"
                 };
        //dichiaro e istanzio la tabella valutazioni
        valutazione[] valutazioni = new valutazione[datiValutazioni.Length];

        static string materia;
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            clsTabelle.caricaStudenti(studenti, datiStudenti);
            int c_studenti = datiStudenti[0].Split(' ').Length;
            settaDgv(dgvStudenti, studenti.Length, c_studenti);
            visualizzaTabellaStudenti(dgvStudenti, studenti);
            clsTabelle.caricaValutazioni(valutazioni, datiValutazioni);
            int c_valutazioni = datiValutazioni[0].Split(' ').Length+1;
            settaDgv(dgvValutazioni, valutazioni.Length, c_valutazioni);
            visualizzaTabellaValutazioni(dgvValutazioni, valutazioni);
            popolaCmbNominativiStudenti(cmbNominativiStudenti, studenti);
            lsbValutazioniStudente.Visible = false;
            popolaCmbMaterie(cmbMaterie, valutazioni);
        }

        private void popolaCmbMaterie(ComboBox cmb, valutazione[] valutazioni)
        {
            string s = "";
            for(int i = 0; i < valutazioni.Length; i++)
            {
                if (!s.Contains(valutazioni[i].materia))
                    s += valutazioni[i].materia + ",";
            }
            string[] v = s.Split(',');
            for(int i = 0; i < v.Length-1; i++)
                cmb.Items.Add(v[i]);
        }

        private void popolaCmbNominativiStudenti(ComboBox cmb, studente[] studenti)
        {
            for (int i = 0; i < studenti.Length; i++) 
                cmb.Items.Add(studenti[i].cognome+" " + studenti[i].nome);
        }

        private void visualizzaTabellaValutazioni(DataGridView dgv, valutazione[] valutazioni)
        {
            intestaTabella(dgv, "PROGR,VOTO,MATERIA,MATR");
            for (int i = 0; i < valutazioni.Length; i++)
            {
                dgv.Rows[i].Cells[0].Value = valutazioni[i].progr;
                dgv.Rows[i].Cells[1].Value = valutazioni[i].voto;
                dgv.Rows[i].Cells[2].Value = valutazioni[i].materia;
                dgv.Rows[i].Cells[3].Value = valutazioni[i].matr;
            }
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void visualizzaTabellaStudenti(DataGridView dgv, studente[] studenti)
        {
            intestaTabella(dgv, "MATR,COGNOME,NOME,CLASSE");
            for (int i = 0; i < studenti.Length; i++)
            {
                dgv.Rows[i].Cells[0].Value = studenti[i].matr;
                dgv.Rows[i].Cells[1].Value = studenti[i].cognome;
                dgv.Rows[i].Cells[2].Value = studenti[i].nome;
                dgv.Rows[i].Cells[3].Value = studenti[i].classe;
            }
            dgv.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void intestaTabella(DataGridView dgv, string header)
        {
            string[] v=header.Split(',');
            for (int i = 0; i < v.Length; i++)
                dgv.Columns[i].HeaderText= v[i];
        }

        private void settaDgv(DataGridView dgv, int r, int c)
        {
            //matrice unidimensionale
            dgv.RowCount = r;
            dgv.ColumnCount = c;
            dgv.RowHeadersVisible = false;
        }

        private void btnCercaValutazioniStudente_Click(object sender, EventArgs e)
        {
            int matr;
            lsbValutazioniStudente.Visible = false;
            lsbValutazioniStudente.Items.Clear();
            if (cmbNominativiStudenti.Text == "")
                MessageBox.Show("Selezionare lo studente");
            else
            {
                matr=clsTabelle.cercaMatricolaNominativo(studenti,cmbNominativiStudenti.Text);
                //clsTabelle.cercaValutazioniStudenteNonOttimizzato(valutazioni, matr,lsbValutazioniStudente);
                clsTabelle.cercaValutazioniStudenteOttimizzato(valutazioni, matr, lsbValutazioniStudente);
                if (lsbValutazioniStudente.Items.Count != 0)
                    lsbValutazioniStudente.Visible = true;
                else
                    MessageBox.Show("Lo studente non ha valutazioni");
            }              
        }

        private void btnContaValutazioneStudenti_Click(object sender, EventArgs e)
        {
            //conto voti per ogni studente
            //parto dalle valutazioni ordinate per matricola
            clsTabelle.ordinaValutazioniInBaseMatricola(valutazioni);
            clsTabelle.ContaValutazioniPerOgniStudente(valutazioni, studenti);
        }

        private void btnCercaStudentiSenzaVoti_Click(object sender, EventArgs e)
        {
            clsTabelle.ordinaValutazioniInBaseMatricola(valutazioni);
            int[] a = new int[studenti.Length];
            clsTabelle.CercaMatricolaStudentiConVoti(valutazioni, a);
            clsTabelle.CercaStudentiSenzaVoti(studenti, a);
        }

        private void btnCercaMediaMagMin_Click(object sender, EventArgs e)
        {
            clsTabelle.ordinaValutazioniInBaseMatricola(valutazioni);
            clsTabelle.MediaMaxMin(valutazioni, studenti);
        }

        private void btnContaVotiMateria_Click(object sender, EventArgs e)
        {
            //materia = Interaction.InputBox("Inserisci la materia");
            //materia = cmbMaterie.Text;
            materia = SelezionaMateriaDaRadio();
            if (materia.Length == 0)
                MessageBox.Show("Devi selezionare una materia!");
            else
            {
                MessageBox.Show($"Nella materia {materia} ci sono {clsTabelle.CercaValutazioniMaterie(valutazioni, materia).ToString()} voti");
            }
        }

        private string SelezionaMateriaDaRadio()
        {
            string materia = "";
            if (rdbChimica.Checked)
                materia = "Chimica";
            else if (rdbFisica.Checked)
                materia = "Fisica";
            else if (rdbMatematica.Checked)
                materia = "Matematica";
            return materia;
        }

        private void dgvValutazioni_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            materia = dgvValutazioni.Rows[i].Cells[2].Value.ToString();
        }

        private void btnContaValutazioniPerMateria_Click(object sender, EventArgs e)
        {
            clsTabelle.ordinaValutazioniInBaseMateria(valutazioni);
            clsTabelle.ContraValutazioniPerOgniMateria(valutazioni);
        }

        private void btnCercaStudentiClassi_Click(object sender, EventArgs e)
        {
            string selezionate = "";
            if (chk1A.Checked)
                selezionate += "1A" + ",";
            if (chk2A.Checked)
                selezionate += "2A" + ",";
            if (chk2B.Checked)
                selezionate += "2B" + ",";
            clsTabelle.CercaStudentiClassiSelezionate(studenti, selezionate);
        }

        private void btnContaValutazioniTraDueVoti_Click(object sender, EventArgs e)
        {
            clsTabelle.OrdinaValutazioniInBaseVoto(valutazioni);
            // clsTabelle.StalinSort(valutazioni);
            clsTabelle.ContaVotiTraDueValori(studenti, valutazioni, nudMin.Value, nudMax.Value);
        }

        private void nudMin_ValueChanged(object sender, EventArgs e)
        {
            int min = Convert.ToInt32(nudMin.Value);
            nudMax.Minimum = min;
        }
    }
}
