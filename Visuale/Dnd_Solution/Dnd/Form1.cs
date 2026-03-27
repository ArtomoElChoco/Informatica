using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dnd
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int choice = 0;
        static Random rnd = new Random();

        private void btn1_Click(object sender, EventArgs e)
        {
            int n = Convert.ToInt32(txt1.Text);
            int som = 0;
            if (rdb1.Checked == true)
                choice = 4;
            else if (rdb2.Checked == true)
                choice = 6;
            else if (rdb3.Checked == true)
                choice = 8;
            else if (rdb4.Checked == true)
                choice = 10;
            else if (rdb5.Checked == true)
                choice = 12;
            else if (rdb6.Checked == true)
                choice = 20;
            else if (rdb7.Checked == true)
                choice = 100;
            if (choice == 0)
                MessageBox.Show("Selezionare dado");
            else
            {
                for (int i = 0; i < n; i++)
                    som += rnd.Next(1, 5);
                btn1.Text = som.ToString();
            }
        }

        private void rdb1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdb2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdb3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdb4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdb5_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdb6_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdb7_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
