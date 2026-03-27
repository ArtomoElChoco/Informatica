using System;
using System.Drawing;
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
            foreach (Button btn in Controls)
                btn.Enabled = isAbilitato;
            btnInizia.Enabled = true;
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
            foreach (Button btn in Controls)
            {
                btn.Text = "";
                btn.BackColor = SystemColors.Control;
            }
            btnInizia.Text = "INIZIA";
        }

        private void btn_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int i = int.Parse(btn.Tag.ToString().Substring(0, 1));
            int j = int.Parse(btn.Tag.ToString().Substring(2, 1));
            btn.BackColor = turno == 1 ? Color.LightSeaGreen : Color.LightSalmon;
            btn.Text = turno == 1 ? "X" : "O";
            a[i, j] = turno;
            turno = turno == 1 ? 0 : 1;
            btn.Enabled = false;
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
