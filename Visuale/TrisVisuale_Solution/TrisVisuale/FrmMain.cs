using System;
using System.Windows.Forms;

namespace TrisVisuale
{
    public partial class FrmMain : Form
    {
        int[,] a = new int[3,3];
        int turno; // X = 1 ... O = 0
        
        // Costruttore
        public FrmMain()
        {
            InitializeComponent();
            AbilitazionePulsanti(false);

        }

        private void AbilitazionePulsanti(bool isAbilitato)
        {
            btn1.Enabled = isAbilitato;
            btn2.Enabled = isAbilitato;
            btn3.Enabled = isAbilitato;
            btn4.Enabled = isAbilitato;
            btn5.Enabled = isAbilitato;
            btn6.Enabled = isAbilitato;
            btn7.Enabled = isAbilitato;
            btn8.Enabled = isAbilitato;
            btn9.Enabled = isAbilitato;
        }

        private void btnInizia_Click(object sender, System.EventArgs e)
        {
            AbblencaCaselle();
            AbilitazionePulsanti(true);
            // Inizializzo Matrice Sottostante
            for(int i = 0; i < 3; i++)
                for(int j = 0; j < 3; j++)
                    a[i,j] = -1;
            // Inizia il giocatore X
            turno = 1;
        }

        private void AbblencaCaselle()
        {
            btn1.Text = "";
            btn2.Text = "";
            btn3.Text = "";
            btn4.Text = "";
            btn5.Text = "";
            btn6.Text = "";
            btn7.Text = "";
            btn8.Text = "";
            btn9.Text = "";
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            btn1.Text = turno == 1 ? "X" : "O";
            a[0, 0] = turno == 1 ? 1 : 0;
            turno = turno == 1 ? 0 : 1;
            btn1.Enabled = false;
            ControllaVincita();
        }


        private void btn2_Click(object sender, EventArgs e)
        {
            btn2.Text = turno == 1 ? "X" : "O";
            a[0, 1] = turno == 1 ? 1 : 0;
            turno = turno == 1 ? 0 : 1;
            btn2.Enabled = false;
            ControllaVincita();
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            btn3.Text = turno == 1 ? "X" : "O";
            a[0, 2] = turno == 1 ? 1 : 0;
            turno = turno == 1 ? 0 : 1;
            btn3.Enabled = false;
            ControllaVincita();
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            btn4.Text = turno == 1 ? "X" : "O";
            a[1, 0] = turno == 1 ? 1 : 0;
            turno = turno == 1 ? 0 : 1;
            btn4.Enabled = false;
            ControllaVincita();
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            btn5.Text = turno == 1 ? "X" : "O";
            a[1, 1] = turno == 1 ? 1 : 0;
            turno = turno == 1 ? 0 : 1;
            btn5.Enabled = false;
            ControllaVincita();
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            btn6.Text = turno == 1 ? "X" : "O";
            a[1, 2] = turno == 1 ? 1 : 0;
            turno = turno == 1 ? 0 : 1;
            btn6.Enabled = false;
            ControllaVincita();
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            btn7.Text = turno == 1 ? "X" : "O";
            a[2, 0] = turno == 1 ? 1 : 0;
            turno = turno == 1 ? 0 : 1;
            btn7.Enabled = false;
            ControllaVincita();
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            btn8.Text = turno == 1 ? "X" : "O";
            a[2, 1] = turno == 1 ? 1 : 0;
            turno = turno == 1 ? 0 : 1;
            btn8.Enabled = false;
            ControllaVincita();
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            btn9.Text = turno == 1 ? "X" : "O";
            a[2, 2] = turno == 1 ? 1 : 0;
            turno = turno == 1 ? 0 : 1;
            btn9.Enabled = false;
            ControllaVincita();
        }
        private void ControllaVincita()
        {
            if(
                // Prima Riga
                ((a[0, 0] == a[0, 1]) && (a[0, 1] == a[0, 2]) && (a[0, 0] != -1))
                ||
                // Seconda Riga
                ((a[1, 0] == a[1, 1]) && (a[1, 1] == a[1, 2]) && (a[1, 0] != -1))
                ||
                // Terza Riga
                ((a[2, 0] == a[2, 1]) && (a[2, 1] == a[2, 2]) && (a[2, 0] != -1))
                ||
                // Prima Colonna
                ((a[0, 0] == a[1, 0]) && (a[1, 0] == a[2, 0]) && (a[0, 0] != -1))
                ||
                // Seconda Colonna
                ((a[0, 1] == a[1, 1]) && (a[1, 1] == a[2, 1]) && (a[0, 1] != -1))
                ||
                // Terza Colonna
                ((a[0, 2] == a[1, 2]) && (a[1, 2] == a[2, 2]) && (a[0, 2] != -1))
                ||
                // Diagonale Principale
                ((a[0, 0] == a[1, 1]) && (a[1, 1] == a[2, 2]) && (a[0, 0] != -1))
                ||
                // Diagonale Secondaria
                ((a[0, 2] == a[1, 1]) && (a[1, 1] == a[2, 0]) && (a[0, 2] != -1))
                )
            {
                // Ha vinto il contrario della variabile Turno
                MessageBox.Show(turno == 1 ? "Ha vinto giocatore O" : "Ha vinto giocatore X");
                AbilitazionePulsanti(false);
            }
        }
    }
}
