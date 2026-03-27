using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Forza_4
{
    public partial class FormMain : Form
    {
        const int n_righe = 6, n_colonne = 7;
        static char[,] campo; //Matrice per la griglia per inserimento gettoni
        static char giocatore_corrente; //X oppure 0 per giocatori
        static bool vittoria;
        static bool pareggio;

        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            settaDgv(dgvCampo, n_righe, n_colonne);
            this.Width = 50 * n_colonne + 24;
            this.Height = 50 * n_righe + 140;
            Inizializza();
        }

        private void settaDgv(DataGridView dgv, int r, int c)
        {
            //matrice unidimensionale
            dgv.RowCount = r;
            dgv.ColumnCount = c;
            dgv.RowHeadersVisible = false;
            dgv.ColumnHeadersVisible = false;
            dgv.ClearSelection();
            dgv.ReadOnly = true;
            for (int i = 0; i < r; i++)
            {
                dgvCampo.Rows[i].Height = 50;
            }
            for (int j = 0; j < c; j++)
            { 
                dgvCampo.Columns[j].Width = 50;
            }
        }

        private void btn_Click(object sender, EventArgs e)
        {
            Button btnPremuto = (Button)sender;
            // MessageBox.Show("Colonna: " + btnPremuto.Tag);
            int colonna = Convert.ToInt32(btnPremuto.Tag);
            if (campo[0, colonna] == '*')
            {
                int riga = Cls_Forza_4.Posiziona_Gettone(campo, colonna, giocatore_corrente);
                // Cls_Forza_4.Stampa_Campo(campo);
                dgvCampo.Rows[riga].Cells[colonna].Value = giocatore_corrente;
                dgvCampo.Rows[riga].Cells[colonna].Style.BackColor = giocatore_corrente == 'X' ? Color.Red : Color.Yellow;
                dgvCampo.ClearSelection();
                //Controllo Vittoria
                vittoria = Cls_Forza_4.Controlla_Vittoria(campo, riga, colonna, giocatore_corrente);
                //Controllo Pareggio
                pareggio = Cls_Forza_4.Controlla_Pareggio(campo);
                giocatore_corrente = giocatore_corrente == 'X' ? '0' : 'X';
            }
            else
            {
                MessageBox.Show("Colonna Piena, Riprova...");
            }
            if (vittoria)
            {
                string giocatore_vincente = giocatore_corrente == 'X' ? "giallo" : "rosso";
                MessageBox.Show($"Vince il giocatore {giocatore_vincente}!!!");
            }
        }

        private void btnGioca_Click(object sender, EventArgs e)
        {
            Inizializza(true);
            dgvCampo.Rows.Clear();
            settaDgv(dgvCampo, n_righe, n_colonne);
        }

        void Inizializza(bool abilitaBottoni = false)
        {
            //Inizializzo il campo
            campo = new char[n_righe, n_colonne];
            giocatore_corrente = 'X';
            //Inizializzo matrice con valori predefiniti '*'
            Cls_Forza_4.Inizializza_Campo(campo);
            foreach(var item in this.Controls)
            {
                if(item is Button)
                {
                    Button btn = (Button)item;
                    if(btn.Tag != null)
                    {
                        btn.Enabled = abilitaBottoni;
                    }
                }
            }
        }

    }
}
