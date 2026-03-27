using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProvaVisuale
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        Label lbl;
        Button btn;

        private void frmMain_Load(object sender, EventArgs e)
        {
            for(int i = 0; i < 2; i++)
            {
                btn = new Button();
                btn.Name = $"btn{i+1}";
                btn.Size = new Size(50, 50);
                btn.Location = new Point(i*btn.Width, 0);
                btn.Click += Btn_Click;
                Controls.Add(btn);
            }
            lbl = new Label();
            lbl.Size = new Size(100, 100);
            lbl.Location = new Point(btn.Width*2, btn.Height/4);
            Controls.Add(lbl);
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            lbl.Text = $"Hai premuto il pulsante numero {btn.Name[3]}";
        }
    }
}
