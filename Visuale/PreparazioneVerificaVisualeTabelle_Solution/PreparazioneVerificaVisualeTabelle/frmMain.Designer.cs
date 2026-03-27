namespace PreparazioneVerificaVisualeTabelle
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
            this.cmbStudente = new System.Windows.Forms.ComboBox();
            this.btnCercaValutazioniStudente = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudenti)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvValutazioni)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvStudenti
            // 
            this.dgvStudenti.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudenti.Location = new System.Drawing.Point(50, 51);
            this.dgvStudenti.Name = "dgvStudenti";
            this.dgvStudenti.RowHeadersWidth = 51;
            this.dgvStudenti.RowTemplate.Height = 24;
            this.dgvStudenti.Size = new System.Drawing.Size(438, 306);
            this.dgvStudenti.TabIndex = 1;
            this.dgvStudenti.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStudenti_CellContentClick_1);
            // 
            // dgvValutazioni
            // 
            this.dgvValutazioni.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvValutazioni.Location = new System.Drawing.Point(624, 51);
            this.dgvValutazioni.Name = "dgvValutazioni";
            this.dgvValutazioni.RowHeadersWidth = 51;
            this.dgvValutazioni.RowTemplate.Height = 24;
            this.dgvValutazioni.Size = new System.Drawing.Size(438, 306);
            this.dgvValutazioni.TabIndex = 2;
            // 
            // cmbStudente
            // 
            this.cmbStudente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStudente.FormattingEnabled = true;
            this.cmbStudente.Location = new System.Drawing.Point(50, 383);
            this.cmbStudente.Name = "cmbStudente";
            this.cmbStudente.Size = new System.Drawing.Size(152, 24);
            this.cmbStudente.TabIndex = 3;
            // 
            // btnCercaValutazioniStudente
            // 
            this.btnCercaValutazioniStudente.Location = new System.Drawing.Point(251, 375);
            this.btnCercaValutazioniStudente.Name = "btnCercaValutazioniStudente";
            this.btnCercaValutazioniStudente.Size = new System.Drawing.Size(237, 39);
            this.btnCercaValutazioniStudente.TabIndex = 4;
            this.btnCercaValutazioniStudente.Text = "CERCA VALUTAZIONI STUDENTE";
            this.btnCercaValutazioniStudente.UseVisualStyleBackColor = true;
            this.btnCercaValutazioniStudente.Click += new System.EventHandler(this.btnCercaValutazioniStudente_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1118, 598);
            this.Controls.Add(this.btnCercaValutazioniStudente);
            this.Controls.Add(this.cmbStudente);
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
        private System.Windows.Forms.ComboBox cmbStudente;
        private System.Windows.Forms.Button btnCercaValutazioniStudente;
    }
}

