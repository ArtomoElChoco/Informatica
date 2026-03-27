using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MemoryVisuale
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        const int DIM = 4;
        const int BTNSIZE = 80;
        int TENT = 10;

        static Random rnd = new Random();
        int[,] campo;
        Button[,] buttons;
        int num1, num2;
        string pos1, pos2;
        int cont = 0;

        private void frmMain_Load(object sender, EventArgs e)
        {
            DisegnaCampo();
            DisegnaControlli();
            this.Size = new Size(DIM * (BTNSIZE + 5), DIM * (BTNSIZE + 11) + 80);
        }

        private void DisegnaControlli()
        {
            Button btn = new Button();
            btn.Name = "btnGioca";
            btn.Text = "AVVIA PARTITA";
            btn.Font = new Font("Arial", 18, FontStyle.Bold);
            btn.Size = new Size(DIM * BTNSIZE, 50);
            btn.Location = new Point(0, DIM*BTNSIZE);
            btn.Cursor = Cursors.Hand;
            btn.Click += btnGioca_Click;
            this.Controls.Add(btn);

            Label lbl = new Label();
            lbl.Name = "lblMessaggi";
            lbl.Text = $"HAI ANCORA: {TENT} tentativi";
            lbl.Font = new Font("Arial", 10);
            lbl.AutoSize = false;
            lbl.Size = new Size(DIM * BTNSIZE, 20);
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            lbl.Location = new Point(0, btn.Location.Y + btn.Height + 4);
            Controls.Add(lbl);
        }

        private void btnGioca_Click(object sender, EventArgs e)
        {
            // Genera Valori in matrice campo
            TENT = 10;
            cont = 0;
            this.Controls["lblMessaggi"].Text = $"HAI ANCORA: {TENT} tentativi";
            campo = new int[DIM, DIM];
            for(int num = 1; num <= DIM*DIM/2; num++)
            {
                int posI, posJ;
                for (int count = 0; count < 2; count++)
                {
                    do
                    {
                        posI = rnd.Next(0, DIM);
                        posJ = rnd.Next(0, DIM);
                    }
                    while (campo[posI, posJ] != 0);
                    campo[posI, posJ] = num;
                    //this.Controls[$"btn-{posI}_{posJ}"].Text = num.ToString();
                    //this.Controls[$"btn-{posI}_{posJ}"].Enabled = true;
                    buttons[posI, posJ].Text = "";
                    buttons[posI, posJ].Enabled = true;
                    buttons[posI, posJ].UseVisualStyleBackColor = true;
                }
            }

            foreach (Control item in this.Controls)
                if (item.Name != "btnGioca")
                    item.Enabled = true;
        }

        private void DisegnaCampo()
        {
            buttons = new Button[DIM, DIM];
            int posX = 0, posY = 0;
            for (int i = 0; i < DIM; i++)
            {
                for(int j = 0; j < DIM; j++)
                {
                    Button btn = new Button();
                    btn.Name = $"btn-{i}_{j}";
                    btn.Tag = $"{i}_{j}";
                    btn.Text = "";
                    btn.Size = new Size(BTNSIZE, BTNSIZE);
                    btn.Location = new Point(posX, posY);
                    btn.Enabled = false;
                    btn.Font = new Font("Arial", 18, FontStyle.Bold);
                    btn.TabStop = false;
                    btn.Click += BtnCampo_Click;
                    this.Controls.Add(btn);
                    posX += BTNSIZE;
                    buttons[i, j] = btn;
                }
                posX = 0; 
                posY += BTNSIZE;
            }
            
        }

        private void BtnCampo_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string[] indici = btn.Tag.ToString().Split('_');
            int i = Convert.ToInt32(indici[0]);
            int j = Convert.ToInt32(indici[1]);
            btn.Text = campo[i, j].ToString();
            btn.Enabled = false;
            //Primo tasto premuto
            if (num1 == 0)
            {
                num1 = campo[i, j];
                pos1 = btn.Name;
                
            }
            //Secondo tasto premuto
            else
            {
                num2 = campo[i, j];
                pos2 = btn.Name;
                if (num2 == num1)
                {
                    btn.BackColor = Color.Green;
                    this.Controls[pos1].BackColor = Color.Green;
                    this.Controls[pos1].Text = num1.ToString();
                    cont++;
                    if(cont == 8)
                    {
                        this.Controls["lblMessaggi"].Text = "HAI VINTO!";
                    }
                }
                else
                {
                    Thread.Sleep(1000);
                    this.Controls[pos1].Text = "";
                    this.Controls[pos2].Text = "";
                    this.Controls[pos1].Enabled = true;
                    this.Controls[pos2].Enabled = true;
                    TENT--;
                    this.Controls["lblMessaggi"].Text = $"HAI ANCORA: {TENT} tentativi";

                    if (TENT == 0)
                    {
                        this.Controls["lblMessaggi"].Text = "HAI PERSO!";
                        foreach (Control item in this.Controls)
                        {
                            if (item.Name != "btnGioca" && item.Name != "lblMessaggi")
                                item.Enabled = false;
                        }
                    }
                }
                num1 = num2 = 0;
                pos1 = pos2 = "";
            }
        }
    }
}