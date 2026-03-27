using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calcolatrice
{
    public partial class Form1 : Form
    {
        public int ris1 = 0;
        public int ris2;
        public int ris3 = 1;
        public int ris4;
        public char sign = ' ';
        public int cont = 0;
        public int cont2 = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            sign = '+';
            ris1 += int.Parse(txtNumero.Text);
            txtNumero.Text = "";
            txtNumero.Focus();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ris1 = 0;
            ris2 = 0;
            ris3 = 0;
            ris4 = 0;
            txtNumero.Text = "";
            txtNumero.Focus();
        }

        private void txtNumero_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            sign = '-';
            ris2 = cont == 0 ? int.Parse(txtNumero.Text) : ris2 - int.Parse(txtNumero.Text);
            cont++;
            txtNumero.Text = "";
            txtNumero.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            sign = '*';
            ris3 *= int.Parse(txtNumero.Text);
            txtNumero.Text = "";
            txtNumero.Focus();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            sign = '/';
            ris4 = cont2 == 0 ? int.Parse(txtNumero.Text) : ris4 / int.Parse(txtNumero.Text);
            txtNumero.Text = "";
            txtNumero.Focus();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (int.Parse(txtNumero.Text) == 0)
                txtNumero.Text = "IMPOSSIBILE";
            else if (txtNumero.Text != "")
            {
                if (sign == '+')
                {
                    ris1 += int.Parse(txtNumero.Text);
                    txtNumero.Text = ris1.ToString();
                    ris1 = 0;
                }
                else if (sign == '-')
                {
                    ris2 -= int.Parse(txtNumero.Text);
                    txtNumero.Text = ris2.ToString();
                    ris2 = 0;
                    cont = 0;
                }
                else if (sign == '*')
                {
                    ris3 *= int.Parse(txtNumero.Text);
                    txtNumero.Text = ris3.ToString();
                    ris3 = 0;
                }
                else
                {
                    ris4 /= int.Parse(txtNumero.Text);
                    txtNumero.Text = ris4.ToString();
                    ris4 = 0;
                    cont2 = 0;
                }
            }
            txtNumero.Focus();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtNumero.Focus();
        }
    }
}
