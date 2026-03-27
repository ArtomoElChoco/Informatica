using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MasterMind
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        const int COLONNE = 4;
        const int TENTATIVI = 5; //righe
        const int MAX = 4;
        static Random rnd = new Random();
        int[,] m;
        int[] segreto = new int[COLONNE];
        Color[] colori = new Color[3] {Color.Cyan, Color.Red, Color.Purple};
        int riga = 0; //Riga a cui siamo arrivati

        private void frmMain_Load(object sender, EventArgs e)
        {
            SettaDgv();
            btnVerifica.Enabled = false;
        }

        private void GeneraSegreto()
        {
            m = new int[TENTATIVI, COLONNE];
            string output = "";
            for (int i = 0; i < COLONNE; i++)
            {
                segreto[i] = rnd.Next(1, MAX);
            }
        }

        private void SettaDgv()
        {
            dgv1.RowCount = TENTATIVI;
            dgv1.ColumnCount = COLONNE;
            dgv1.ReadOnly = true;
            dgv1.AllowUserToResizeRows = false;
            dgv1.AllowUserToResizeColumns = false;
            dgv1.RowHeadersVisible = false;
            dgv1.ColumnHeadersVisible = false;
            dgv1.Font = new Font("Arial", 18, FontStyle.Bold);
            dgv1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            for (int i = 0; i < TENTATIVI; i++)
                for(int j = 0; j < COLONNE; j++)
                {
                    //dgv1.Rows[i].Cells[j].Style.BackColor = Color.White;
                    dgv1.Rows[i].Height = 75;
                    dgv1.Columns[j].Width = 75;
                }
            foreach (Button btn in groupBox1.Controls)
            {
                btn.Enabled = false;
            }
            dgv1.ClearSelection();
            dgv1.Enabled = false;
        }

        private void btnGioca_Click(object sender, EventArgs e)
        {
            GeneraSegreto();
            foreach (Button btn in groupBox1.Controls)
            {
                btn.Enabled = true;
                btn.Tag = "1";
                btn.BackColor = colori[0];
            }
            riga = 0;
            PulisciDgv();
            ImpostaPulsanti();
        }

        private void PulisciDgv()
        {
            for (int i = 0; i < TENTATIVI; i++)
                for (int j = 0; j < COLONNE; j++)
                {
                    dgv1.Rows[i].Cells[j].Value = "";
                    dgv1.Rows[i].Cells[j].Style.BackColor = Color.White;
                }
            dgv1.DefaultCellStyle.BackColor = SystemColors.Control;
        }

        private void ImpostaPulsanti()
        {
            btnVerifica.Enabled = true;
        }

        private void btn_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int n = Convert.ToInt32(btn.Tag);
            if (n == 3)
                n = 1;
            else
                n++;
            btn.Tag = n;
            btn.BackColor = colori[n - 1];
        }

        private void btnVerifica_Click(object sender, EventArgs e)
        {
            int[] numeri = { Convert.ToInt32(btn1.Tag), Convert.ToInt32(btn2.Tag), Convert.ToInt32(btn3.Tag), Convert.ToInt32(btn4.Tag) };
            dgv1.Rows[riga].Cells[0].Style.BackColor = colori[Convert.ToInt32(btn1.Tag)-1];
            dgv1.Rows[riga].Cells[1].Style.BackColor = colori[Convert.ToInt32(btn2.Tag)-1];
            dgv1.Rows[riga].Cells[2].Style.BackColor = colori[Convert.ToInt32(btn3.Tag)-1];
            dgv1.Rows[riga].Cells[3].Style.BackColor = colori[Convert.ToInt32(btn4.Tag)-1];
            int cont = 0;
            for(int i = 0; i < COLONNE; i++)
            {
                if (dgv1.Rows[riga].Cells[i].Style.BackColor == colori[segreto[i]-1])
                {
                    cont++;
                    dgv1.Rows[riga].Cells[i].Style.BackColor = Color.LightGreen;
                }
            }
            if (cont == 4)
            {
                MessageBox.Show("HAI INDOVINATO");
                btnVerifica.Enabled = false;
                foreach (Control item in groupBox1.Controls)
                    item.Enabled = false;
            }
            else if(riga == TENTATIVI-1)
            {
                MessageBox.Show("HAI PERSO");
                btnVerifica.Enabled = false;
                foreach (Button btn in groupBox1.Controls)
                {
                    btn.Enabled = false;
                }
            }
                riga++;
        }
    }
}
