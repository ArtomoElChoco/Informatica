using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ArrayInGriglia
{
    public partial class FrmMain : Form
    {
        static string[] cognomi = new string[] { "Picco", "Drago", "Bergese", "Cannella", "Revello", "Gallo", "Barbero" };
        int[,] a = new int[cognomi.Length, 5];
        string[] partiti = new string[] { "Sinistra", "Centro", "Destra", "Sinistra", "Centro", "Destra", "Centro" };
        public FrmMain()
        {
            InitializeComponent();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            // Passo il nome della dgv da settare, il numero di righe e colonne
            SettaDgv(DgvVettore, cognomi.Length, 1);
            ClsVettori.VisualizzqaVettore(cognomi, DgvVettore);
            SettaDgv(dgvPartiti, partiti.Length, 1);
            ClsVettori.VisualizzqaVettore(partiti, dgvPartiti);
            SettaDgv(dgvmatrici, a.GetLength(0), a.GetLength(1));
            ClsMatrici.CaricaMatriceRandom(a);
            ClsMatrici.VisualizzaMatrice(a, dgvmatrici);
        }

        private void SettaDgv(DataGridView dgv, int r, int c)
        {
            // Matrice unidimensionale
            dgv.RowCount = r;
            dgv.ColumnCount = c;
            dgv.ColumnHeadersVisible = false;
            dgv.RowHeadersVisible = false;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btn1_Click(object sender, EventArgs e)
        {
            int somma;
            int max = int.MinValue;
            int i_max = 0;
            for(int i = 0; i < a.GetLength(0); i++)
            {
                somma = 0;
                for(int j = 0; j < a.GetLength(1); j++)
                {
                    somma += a[i, j];
                }
                if (somma > max)
                {
                    max = somma;
                    i_max = i;
                }
            }
            MessageBox.Show($"Il sindaco è {cognomi[i_max]} del partito {partiti[i_max]} con {max} voti");
        }

        private void dgvPartiti_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btn2_Click(object sender, EventArgs e)
        {
            //Suppongo di conoscere quali sono i partiti
            int centro = 0;
            int sinistra = 0;
            int destra = 0;
            int somma = 0;
            for (int i = 0; i < a.GetLength(0); i++)
            {
                somma = 0;
                for (int j = 0; j < a.GetLength(1); j++)
                {
                    somma += a[i, j];
                }
                if (partiti[i] == "Destra")
                {
                    destra += somma; 
                }
                else
                {
                    if (partiti[i] == "Centro")
                        centro += somma;
                    else
                        sinistra += somma;
                }
            }
            int max = int.MinValue;
            string max_partito = "";
            if (sinistra > destra && sinistra > centro)
                MessageBox.Show($"Ha vinto il partito di sinistra con {sinistra} voti");
            else if (destra > sinistra && destra > centro)
                MessageBox.Show($"Ha vinto il partito di destra con {destra} voti");
            else
                MessageBox.Show($"Ha vinto il partito di centro con {centro} voti");
        }
    }
}
