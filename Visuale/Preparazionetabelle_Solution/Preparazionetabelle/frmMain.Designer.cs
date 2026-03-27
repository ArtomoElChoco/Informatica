namespace Preparazionetabelle
{
    partial class frmMain
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvStudenti = new System.Windows.Forms.DataGridView();
            this.dgvValutazioni = new System.Windows.Forms.DataGridView();
            this.btnCercaVotiStudente = new System.Windows.Forms.Button();
            this.cmbStudenti = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudenti)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvValutazioni)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvStudenti
            // 
            this.dgvStudenti.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudenti.Location = new System.Drawing.Point(32, 51);
            this.dgvStudenti.Name = "dgvStudenti";
            this.dgvStudenti.RowHeadersWidth = 51;
            this.dgvStudenti.RowTemplate.Height = 24;
            this.dgvStudenti.Size = new System.Drawing.Size(474, 302);
            this.dgvStudenti.TabIndex = 0;
            this.dgvStudenti.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStudenti_CellContentClick);
            // 
            // dgvValutazioni
            // 
            this.dgvValutazioni.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvValutazioni.Location = new System.Drawing.Point(595, 51);
            this.dgvValutazioni.Name = "dgvValutazioni";
            this.dgvValutazioni.RowHeadersWidth = 51;
            this.dgvValutazioni.RowTemplate.Height = 24;
            this.dgvValutazioni.Size = new System.Drawing.Size(474, 302);
            this.dgvValutazioni.TabIndex = 1;
            // 
            // btnCercaVotiStudente
            // 
            this.btnCercaVotiStudente.Location = new System.Drawing.Point(258, 379);
            this.btnCercaVotiStudente.Name = "btnCercaVotiStudente";
            this.btnCercaVotiStudente.Size = new System.Drawing.Size(248, 59);
            this.btnCercaVotiStudente.TabIndex = 2;
            this.btnCercaVotiStudente.Text = "CERCA VOTI STUDENTE";
            this.btnCercaVotiStudente.UseVisualStyleBackColor = true;
            this.btnCercaVotiStudente.Click += new System.EventHandler(this.btnCercaVotiStudente_Click);
            // 
            // cmbStudenti
            // 
            this.cmbStudenti.FormattingEnabled = true;
            this.cmbStudenti.Location = new System.Drawing.Point(91, 397);
            this.cmbStudenti.Name = "cmbStudenti";
            this.cmbStudenti.Size = new System.Drawing.Size(121, 24);
            this.cmbStudenti.TabIndex = 3;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1119, 565);
            this.Controls.Add(this.cmbStudenti);
            this.Controls.Add(this.btnCercaVotiStudente);
            this.Controls.Add(this.dgvValutazioni);
            this.Controls.Add(this.dgvStudenti);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.Name = "frmMain";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.frmMain_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudenti)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvValutazioni)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvStudenti;
        private System.Windows.Forms.DataGridView dgvValutazioni;
        private System.Windows.Forms.Button btnCercaVotiStudente;
        private System.Windows.Forms.ComboBox cmbStudenti;
    }
}

