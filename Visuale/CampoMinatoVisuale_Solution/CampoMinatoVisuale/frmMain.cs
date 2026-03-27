using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CampoMinatoVisuale
{
    public partial class frmMain : Form
    {
        const int RIGHE = 10;
        const int COLONNE = 10;
        const int BTNSIZE = 35;
        const int N_FIORI = 16;

        int cont;

        Button btnGioca = new Button();

        static int[,] campo;

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            this.AutoSize = true;
            this.Width = COLONNE * BTNSIZE + (COLONNE * 1);
            this.Height = RIGHE * BTNSIZE + (RIGHE * 4);
            InizializzaCampo();
        }

        private void InizializzaCampo()
        {
            // campo di gioco
            for(int i = 0; i < RIGHE; i++)
            {
                for(int j = 0; j < COLONNE; j++)
                {
                    Button btn = new Button();
                    btn.Name = $"{i+1},{j+1}";
                    btn.Width = BTNSIZE;
                    btn.Height = BTNSIZE;
                    btn.Left = j * BTNSIZE;
                    btn.Top = i * BTNSIZE;
                    btn.Enabled = false;
                    btn.Click += Btn_Click;
                    this.Controls.Add(btn);
                }
            }
            //pulsante inizio gioco
            btnGioca.Name = "btnGioca";
            btnGioca.Text = "GIOCA";
            btnGioca.Width = BTNSIZE * COLONNE;
            btnGioca.Height = BTNSIZE;
            btnGioca.Left = 0;
            btnGioca.Top = RIGHE * BTNSIZE + BTNSIZE;
            btnGioca.Font = new Font("Book Antiqua", 20, FontStyle.Bold);
            this.Controls.Add(btnGioca);
            btnGioca.Click += BtnGioca_Click;
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string[] temp = btn.Name.Split(',');
            int i = int.Parse(temp[0]);
            int j = int.Parse(temp[1]);
            cont--;

            if (campo[i, j] == 100)
            {
                // Fiore
                MessageBox.Show("HAI PERSO!");
                ScopriCampo();
                AbilitazionePulsante(false);
            }
            else if (campo[i, j] == 0)
            {
                // Prato
                campo[i, j] = -1;
                btn.BackColor = Color.Green;
                btn.Enabled = false;
            }
            else
            {
                // NumeroS
                btn.Text = campo[i, j].ToString();
                btn.BackColor = Color.Yellow;
                btn.Enabled = false;
            }
            if (cont == 0)
            {
                MessageBox.Show("Hai Vinto!");
                AbilitazionePulsante(false);
            }
        }

        private void ScopriCampo()
        {
            for (int i = 1; i <= RIGHE; i++)
            {
                for (int j = 1; j <= COLONNE; j++)
                {
                    string btnName = $"{i},{j}";
                    Button btn = (Button)this.Controls[btnName];
                    if (campo[i, j] == 100)
                    {
                        btn.BackColor = Color.Red;
                        btn.BackgroundImage = new Bitmap("flower.png");
                        btn.BackgroundImageLayout = ImageLayout.Stretch;
                    }
                    else if (campo[i, j] > 0)
                    {
                        btn.BackColor = Color.Yellow;
                        btn.Text = campo[i, j].ToString();
                    }
                    else
                    {
                        btn.BackColor = Color.Green;
                    }
                }
            }
        }

        private void BtnGioca_Click(object sender, EventArgs e)
        {
            cont = (RIGHE * COLONNE) - N_FIORI;
            AbblencaCaselle();
            MettiFiori();
            AbilitazionePulsante(true);
        }

        private void AbblencaCaselle()
        {
            foreach(Button btn in Controls)
            {
                btn.Text = "";
                btn.BackColor = default(Color);
                btn.BackgroundImage = null;
            }
            btnGioca.Text = "GIOCA";
        }

        private void MettiFiori()
        {
            Random rnd = new Random();
            // Il campo ha una cornice vuota intorno
            campo = new int[RIGHE + 2, COLONNE + 2];
            for(int i = 0; i < N_FIORI; i++)
            {
                int x, y;
                do
                {
                    x = rnd.Next(1, COLONNE + 1);
                    y = rnd.Next(1, RIGHE + 1);
                } while (campo[x,y] == 100);
                campo[x, y] = 100;
                MettiNumeroIntorno(x, y);
            }
        }

        private void MettiNumeroIntorno(int x, int y)
        {
            if (campo[x - 1, y - 1] != 100)
                campo[x - 1, y - 1]++;

            if (campo[x - 1, y] != 100)
                campo[x - 1, y]++;

            if (campo[x - 1, y + 1] != 100)
                campo[x - 1, y + 1]++;

            if (campo[x, y - 1] != 100)
                campo[x, y - 1]++;

            if (campo[x, y + 1] != 100)
                campo[x, y + 1]++;

            if (campo[x + 1, y - 1] != 100)
                campo[x + 1, y - 1]++;

            if (campo[x + 1, y] != 100)
                campo[x + 1, y]++;

            if (campo[x + 1, y + 1] != 100)
                campo[x + 1, y + 1]++;
        }

        private void AbilitazionePulsante(bool isAbilitato)
        {
            foreach(Button btn in Controls)
            {
                btn.Enabled = isAbilitato;
            }
            btnGioca.Enabled = true;
        }

        private int GetTitlebarHeight()
        {
            Rectangle screenRectangle = this.RectangleToScreen(this.ClientRectangle);
            int titleHeight = screenRectangle.Top - this.Top;
            return titleHeight;
        }
    }
}
