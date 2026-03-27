using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ForzaQuattro
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }
        const int N_RIGHE = 6;
        const int N_COLONNE = 7;
        static char[,] campo; // Matrice campo gara e inserimento gettoni
        static char giocatoreCorrente; // 'X' oppure '0' per i giocatori
        static bool vittoria; // Diventa true se qualcuno vince
        static bool campoPieno; // Diventa true se il campo è pieno e quindi il gioco finisce in pareggio

        private void frmMain_Load(object sender, EventArgs e)
        {
            settaDgv(dgv1, N_RIGHE, N_COLONNE);
            this.Width = 60 * N_COLONNE + 23;
            this.Height = 60 * N_RIGHE + 160;
            Inizializza();
        }
        private void settaDgv(DataGridView dgv, int r, int c)
        {
            //matrice unidimensionale
            dgv.RowCount = r;
            dgv.ColumnCount = c;
            dgv.RowHeadersVisible = false;
            dgv.ColumnHeadersVisible = false;
            foreach (DataGridViewColumn item in dgv.Columns)
                item.Width = 60;
            foreach (DataGridViewRow item in dgv.Rows)
                item.Height = 60;
        }
        static void Inizializza()
        {
                //Inizializzo il campo
                campo = new char[N_RIGHE, N_COLONNE];
                giocatoreCorrente = 'X';
                //Inizializzare matrice con valori predefiniti: '*'
                ClsForza4.InizializzaCampo(campo);
                //Grafica: visualizzazione matrice campo di gioco
                //ClsForza4.VisualizzaCampo(campo);

                //do // Interazione inserimento gettoni e controllo
                //{
                //    vittoria = false;
                //    campoPieno = false;
                //    colonna = ClsUtils.IntroduciNumero($"Giocatore {giocatoreCorrente}, scegli colonna (1-{N_COLONNE - 1}): ", 1, N_COLONNE);
                //    if (campo[0, colonna - 1] == '*')
                //    {
                //        riga = ClsForza4.PosizionaGettone(campo, colonna - 1, giocatoreCorrente);
                //        ClsForza4.VisualizzaCampo(campo);
                //        //Controlla vittoria
                //        vittoria = ClsForza4.ControllaVittoria(campo, giocatoreCorrente, riga, colonna - 1);
                //        //Controlla campo pieno
                //        campoPieno = ClsForza4.VerificaCampoPieno(campo);
                //        //Cambio giocatore
                //        giocatoreCorrente = giocatoreCorrente == 'X' ? '0' : 'X';
                //    }
                //    else
                //    {
                //        Console.WriteLine("Colonna piena. Riprova");
                //    }
                //} while (!vittoria && !campoPieno);
                giocatoreCorrente = giocatoreCorrente == 'X' ? '0' : 'X';
                Console.WriteLine(vittoria == true ? $"Vince Giocatore {giocatoreCorrente}" : "Campo Pieno: PAREGGIO!");
        }

        public void btn_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            //MessageBox.Show($"Colonna: {btn.Tag}");
            int colonna = Convert.ToInt32(btn.Tag);
            if (campo[0, colonna] == '*')
            {
                int riga = ClsForza4.PosizionaGettone(campo, colonna, giocatoreCorrente);
                //ClsForza4.VisualizzaCampo(campo);
                dgv1[colonna, riga].Value = giocatoreCorrente;
                dgv1[colonna, riga].Style.BackColor = giocatoreCorrente == 'X' ? Color.Red : Color.Yellow;
                dgv1.ClearSelection();
                //Controlla vittoria
                vittoria = ClsForza4.ControllaVittoria(campo, giocatoreCorrente, riga, colonna);
                //Controlla campo pieno
                campoPieno = ClsForza4.VerificaCampoPieno(campo);
                //Cambio giocatore
                giocatoreCorrente = giocatoreCorrente == 'X' ? '0' : 'X';
            }
        }
    }
}
