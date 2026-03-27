using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace VerificaVisuale
{
    public partial class Form1 : Form
    {
        static string[] squadre = new string[] { "JU", "MI", "TO", "IN", "NA" };
        static string[,] risultato = new string[squadre.Length, squadre.Length];
        static Random rnd = new Random();
        public Form1()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CaricaCmb(cmb1, squadre);
            Settadgv(dgv1,squadre.Length + 1, squadre.Length + 1);
            CaricaMatrice(risultato);
            CaricaDgv(dgv1, squadre, risultato);
        }

        private void CaricaCmb(System.Windows.Forms.ComboBox cmb1, string[] squadre)
        {
            for (int i = 0; i < squadre.Length; i++)
                cmb1.Items.Add(squadre[i]);
        }

        private void CaricaMatrice(string[,] m)
        {
            int x = 0;
            int y = 0;
            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    if (i != j)
                    {
                        x = rnd.Next(0, 6);
                        y = rnd.Next(0, 6);
                        m[i, j] = x.ToString() + "-" + y.ToString();
                    }
                }
            }
        }

        private void CaricaDgv(DataGridView dgv, string[] v, string[,] m)
        {
            dgv.Rows[0].Cells[0].Value = "";
            int k = 0;
            for (int i = 1; i < v.Length; i++)
                dgv.Rows[i].Cells[0].Value = v[k++];
            dgv.Rows[v.Length].Cells[0].Value = v[v.Length - 1];
            k = 0;
            for (int i = 1; i < v.Length; i++)
                dgv.Rows[0].Cells[i].Value = v[k++];
            dgv.Rows[0].Cells[v.Length].Value = v[v.Length - 1];
            for(int i = 0; i < m.GetLength(0); i++)
            {
                for(int j = 0; j < m.GetLength(1); j++)
                {
                    if (i != j)
                        dgv.Rows[i+1].Cells[j+1].Value = m[i, j];
                }
            }

        }

        private void Settadgv(DataGridView dgv, int r, int c)
        {
            dgv.RowCount = r;
            dgv.ColumnCount = c;
            dgv.RowHeadersVisible = false;
            dgv.ColumnHeadersVisible = false;
        }

        private void txt1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn1_Click(object sender, EventArgs e)
        {
            string key = cmb1.Text;
            int i = 0;
            int cont = 0;
            int par = 0;
            int vit = 0;
            int per = 0;
            while (key != squadre[i] && i < squadre.Length)
            {
                    i++;
            }
                Andata(risultato, ref cont, i, ref vit, ref par, ref per);
                MessageBox.Show($"{key}: {cont} punti ({vit} vittorie | {par} pareggi | {per} perdite)");
        }

        private void Ritorno(string[,] risultato, ref int cont, int i, ref int vit, ref int par, ref int per)
        {
            string ris = "";
            for (int j = 0; j < risultato.GetLength(0); j++)
            {
                if (i != j)
                {
                    ris = risultato[j, i];
                    if (ris[0] > ris[2])
                    {
                        cont += 3;
                        vit++;
                    }
                    else if (ris[0] == ris[2])
                    {
                        cont += 1;
                        par++;
                    }
                    else
                        per++;
                }
            }
        }

        private void Andata(string[,] risultato, ref int cont, int i, ref int vit, ref int par, ref int per)
        {
            string ris = "";
            for (int j = 0; j < risultato.GetLength(1); j++)
            {
                if (i != j)
                {
                    ris = risultato[i, j];
                    if (ris[0] > ris[2])
                    {
                        cont += 3;
                        vit++;
                    }
                    else if (ris[0] == ris[2])
                    {
                        cont += 1;
                        par++;
                    }
                    else
                        per++;
                }
            }
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            string key = cmb1.Text;
            int i = 0;
            int cont = 0;
            int par = 0;
            int vit = 0;
            int per = 0;
            while (key != squadre[i] && i < squadre.Length)
            {
                i++;
            }
            Andata(risultato, ref cont, i, ref vit, ref par, ref per);
            Ritorno(risultato, ref cont, i, ref vit, ref par, ref per);
            MessageBox.Show($"{key}: {cont} punti ({vit} vittorie | {par} pareggi | {per} perdite)");
        }
    }
}
