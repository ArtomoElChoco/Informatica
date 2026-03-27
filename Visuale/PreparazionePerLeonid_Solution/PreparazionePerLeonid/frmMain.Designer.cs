namespace PreparazionePerLeonid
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
            this.dgvValutazion = new System.Windows.Forms.DataGridView();
            this.cmbStudenti = new System.Windows.Forms.ComboBox();
            this.btnCercaVotiStudente = new System.Windows.Forms.Button();
            this.chk1A = new System.Windows.Forms.CheckBox();
            this.chk2A = new System.Windows.Forms.CheckBox();
            this.chk2B = new System.Windows.Forms.CheckBox();
            this.btnCercaStudentiClasse = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudenti)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvValutazion)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvStudenti
            // 
            this.dgvStudenti.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudenti.Location = new System.Drawing.Point(27, 40);
            this.dgvStudenti.Name = "dgvStudenti";
            this.dgvStudenti.RowHeadersWidth = 51;
            this.dgvStudenti.RowTemplate.Height = 24;
            this.dgvStudenti.Size = new System.Drawing.Size(446, 312);
            this.dgvStudenti.TabIndex = 0;
            // 
            // dgvValutazion
            // 
            this.dgvValutazion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvValutazion.Location = new System.Drawing.Point(570, 40);
            this.dgvValutazion.Name = "dgvValutazion";
            this.dgvValutazion.RowHeadersWidth = 51;
            this.dgvValutazion.RowTemplate.Height = 24;
            this.dgvValutazion.Size = new System.Drawing.Size(446, 312);
            this.dgvValutazion.TabIndex = 1;
            // 
            // cmbStudenti
            // 
            this.cmbStudenti.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStudenti.FormattingEnabled = true;
            this.cmbStudenti.Location = new System.Drawing.Point(27, 381);
            this.cmbStudenti.Name = "cmbStudenti";
            this.cmbStudenti.Size = new System.Drawing.Size(158, 24);
            this.cmbStudenti.TabIndex = 2;
            // 
            // btnCercaVotiStudente
            // 
            this.btnCercaVotiStudente.Location = new System.Drawing.Point(231, 358);
            this.btnCercaVotiStudente.Name = "btnCercaVotiStudente";
            this.btnCercaVotiStudente.Size = new System.Drawing.Size(219, 72);
            this.btnCercaVotiStudente.TabIndex = 3;
            this.btnCercaVotiStudente.Text = "CERCA VOTI STUDENTE";
            this.btnCercaVotiStudente.UseVisualStyleBackColor = true;
            this.btnCercaVotiStudente.Click += new System.EventHandler(this.btnCercaVotiStudente_Click);
            // 
            // chk1A
            // 
            this.chk1A.AutoSize = true;
            this.chk1A.Location = new System.Drawing.Point(140, 459);
            this.chk1A.Name = "chk1A";
            this.chk1A.Size = new System.Drawing.Size(45, 20);
            this.chk1A.TabIndex = 4;
            this.chk1A.Text = "1A";
            this.chk1A.UseVisualStyleBackColor = true;
            // 
            // chk2A
            // 
            this.chk2A.AutoSize = true;
            this.chk2A.Location = new System.Drawing.Point(140, 485);
            this.chk2A.Name = "chk2A";
            this.chk2A.Size = new System.Drawing.Size(45, 20);
            this.chk2A.TabIndex = 5;
            this.chk2A.Text = "2A";
            this.chk2A.UseVisualStyleBackColor = true;
            // 
            // chk2B
            // 
            this.chk2B.AutoSize = true;
            this.chk2B.Location = new System.Drawing.Point(140, 511);
            this.chk2B.Name = "chk2B";
            this.chk2B.Size = new System.Drawing.Size(45, 20);
            this.chk2B.TabIndex = 6;
            this.chk2B.Text = "2B";
            this.chk2B.UseVisualStyleBackColor = true;
            // 
            // btnCercaStudentiClasse
            // 
            this.btnCercaStudentiClasse.Location = new System.Drawing.Point(231, 454);
            this.btnCercaStudentiClasse.Name = "btnCercaStudentiClasse";
            this.btnCercaStudentiClasse.Size = new System.Drawing.Size(219, 81);
            this.btnCercaStudentiClasse.TabIndex = 7;
            this.btnCercaStudentiClasse.Text = "CERCA STUDENTI PER CLASSE";
            this.btnCercaStudentiClasse.UseVisualStyleBackColor = true;
            this.btnCercaStudentiClasse.Click += new System.EventHandler(this.btnCercaStudentiClasse_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1056, 597);
            this.Controls.Add(this.btnCercaStudentiClasse);
            this.Controls.Add(this.chk2B);
            this.Controls.Add(this.chk2A);
            this.Controls.Add(this.chk1A);
            this.Controls.Add(this.btnCercaVotiStudente);
            this.Controls.Add(this.cmbStudenti);
            this.Controls.Add(this.dgvValutazion);
            this.Controls.Add(this.dgvStudenti);
            this.Name = "frmMain";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.frmMain_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudenti)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvValutazion)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvStudenti;
        private System.Windows.Forms.DataGridView dgvValutazion;
        private System.Windows.Forms.ComboBox cmbStudenti;
        private System.Windows.Forms.Button btnCercaVotiStudente;
        private System.Windows.Forms.CheckBox chk1A;
        private System.Windows.Forms.CheckBox chk2A;
        private System.Windows.Forms.CheckBox chk2B;
        private System.Windows.Forms.Button btnCercaStudentiClasse;
    }
}

