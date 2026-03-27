namespace Tabelle_Visuale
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
            this.label1 = new System.Windows.Forms.Label();
            this.dgvStudenti = new System.Windows.Forms.DataGridView();
            this.dgvValutazioni = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.btnCercaValutazioniStudente = new System.Windows.Forms.Button();
            this.cmbNominativiStudenti = new System.Windows.Forms.ComboBox();
            this.lsbValutazioniStudente = new System.Windows.Forms.ListBox();
            this.btnContaValutazioneStudenti = new System.Windows.Forms.Button();
            this.btnCercaStudentiSenzaVoti = new System.Windows.Forms.Button();
            this.btnCercaMediaMagMin = new System.Windows.Forms.Button();
            this.btnContaVotiMateria = new System.Windows.Forms.Button();
            this.cmbMaterie = new System.Windows.Forms.ComboBox();
            this.btnContaValutazioniPerMateria = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdbMatematica = new System.Windows.Forms.RadioButton();
            this.rdbFisica = new System.Windows.Forms.RadioButton();
            this.rdbChimica = new System.Windows.Forms.RadioButton();
            this.chk1A = new System.Windows.Forms.CheckBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chk2A = new System.Windows.Forms.CheckBox();
            this.chk2B = new System.Windows.Forms.CheckBox();
            this.btnCercaStudentiClassi = new System.Windows.Forms.Button();
            this.nudMin = new System.Windows.Forms.NumericUpDown();
            this.btnContaValutazioniTraDueVoti = new System.Windows.Forms.Button();
            this.nudMax = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudenti)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvValutazioni)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMax)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(39, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(111, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "STUDENTI";
            // 
            // dgvStudenti
            // 
            this.dgvStudenti.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudenti.Location = new System.Drawing.Point(43, 56);
            this.dgvStudenti.Name = "dgvStudenti";
            this.dgvStudenti.Size = new System.Drawing.Size(316, 150);
            this.dgvStudenti.TabIndex = 1;
            // 
            // dgvValutazioni
            // 
            this.dgvValutazioni.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvValutazioni.Location = new System.Drawing.Point(402, 56);
            this.dgvValutazioni.Name = "dgvValutazioni";
            this.dgvValutazioni.Size = new System.Drawing.Size(316, 150);
            this.dgvValutazioni.TabIndex = 3;
            this.dgvValutazioni.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvValutazioni_CellClick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(398, 29);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(144, 24);
            this.label2.TabIndex = 2;
            this.label2.Text = "VALUTAZIONI";
            // 
            // btnCercaValutazioniStudente
            // 
            this.btnCercaValutazioniStudente.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCercaValutazioniStudente.Location = new System.Drawing.Point(183, 264);
            this.btnCercaValutazioniStudente.Name = "btnCercaValutazioniStudente";
            this.btnCercaValutazioniStudente.Size = new System.Drawing.Size(219, 23);
            this.btnCercaValutazioniStudente.TabIndex = 4;
            this.btnCercaValutazioniStudente.Text = "CERCA VALUTAZIONI STUDENTE";
            this.btnCercaValutazioniStudente.UseVisualStyleBackColor = true;
            this.btnCercaValutazioniStudente.Click += new System.EventHandler(this.btnCercaValutazioniStudente_Click);
            // 
            // cmbNominativiStudenti
            // 
            this.cmbNominativiStudenti.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNominativiStudenti.FormattingEnabled = true;
            this.cmbNominativiStudenti.Location = new System.Drawing.Point(43, 264);
            this.cmbNominativiStudenti.Name = "cmbNominativiStudenti";
            this.cmbNominativiStudenti.Size = new System.Drawing.Size(121, 21);
            this.cmbNominativiStudenti.Sorted = true;
            this.cmbNominativiStudenti.TabIndex = 5;
            // 
            // lsbValutazioniStudente
            // 
            this.lsbValutazioniStudente.FormattingEnabled = true;
            this.lsbValutazioniStudente.Location = new System.Drawing.Point(43, 304);
            this.lsbValutazioniStudente.Name = "lsbValutazioniStudente";
            this.lsbValutazioniStudente.Size = new System.Drawing.Size(120, 95);
            this.lsbValutazioniStudente.TabIndex = 6;
            // 
            // btnContaValutazioneStudenti
            // 
            this.btnContaValutazioneStudenti.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnContaValutazioneStudenti.Location = new System.Drawing.Point(183, 304);
            this.btnContaValutazioneStudenti.Name = "btnContaValutazioneStudenti";
            this.btnContaValutazioneStudenti.Size = new System.Drawing.Size(219, 22);
            this.btnContaValutazioneStudenti.TabIndex = 7;
            this.btnContaValutazioneStudenti.Text = "CONTA VALUTAZIONE STUDENTI";
            this.btnContaValutazioneStudenti.UseVisualStyleBackColor = true;
            this.btnContaValutazioneStudenti.Click += new System.EventHandler(this.btnContaValutazioneStudenti_Click);
            // 
            // btnCercaStudentiSenzaVoti
            // 
            this.btnCercaStudentiSenzaVoti.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCercaStudentiSenzaVoti.Location = new System.Drawing.Point(183, 342);
            this.btnCercaStudentiSenzaVoti.Name = "btnCercaStudentiSenzaVoti";
            this.btnCercaStudentiSenzaVoti.Size = new System.Drawing.Size(219, 22);
            this.btnCercaStudentiSenzaVoti.TabIndex = 8;
            this.btnCercaStudentiSenzaVoti.Text = "CERCA STUDENTI SENZA VOTI";
            this.btnCercaStudentiSenzaVoti.UseVisualStyleBackColor = true;
            this.btnCercaStudentiSenzaVoti.Click += new System.EventHandler(this.btnCercaStudentiSenzaVoti_Click);
            // 
            // btnCercaMediaMagMin
            // 
            this.btnCercaMediaMagMin.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCercaMediaMagMin.Location = new System.Drawing.Point(418, 264);
            this.btnCercaMediaMagMin.Name = "btnCercaMediaMagMin";
            this.btnCercaMediaMagMin.Size = new System.Drawing.Size(300, 23);
            this.btnCercaMediaMagMin.TabIndex = 9;
            this.btnCercaMediaMagMin.Text = "CERCA STUDENTI CON MEDIA VOTI MAGGIORE E MINORE";
            this.btnCercaMediaMagMin.UseVisualStyleBackColor = true;
            this.btnCercaMediaMagMin.Click += new System.EventHandler(this.btnCercaMediaMagMin_Click);
            // 
            // btnContaVotiMateria
            // 
            this.btnContaVotiMateria.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnContaVotiMateria.Location = new System.Drawing.Point(514, 303);
            this.btnContaVotiMateria.Name = "btnContaVotiMateria";
            this.btnContaVotiMateria.Size = new System.Drawing.Size(204, 23);
            this.btnContaVotiMateria.TabIndex = 10;
            this.btnContaVotiMateria.Text = "CONTA I VOTI DI UNA MATERIA";
            this.btnContaVotiMateria.UseVisualStyleBackColor = true;
            this.btnContaVotiMateria.Click += new System.EventHandler(this.btnContaVotiMateria_Click);
            // 
            // cmbMaterie
            // 
            this.cmbMaterie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMaterie.FormattingEnabled = true;
            this.cmbMaterie.Location = new System.Drawing.Point(418, 303);
            this.cmbMaterie.Name = "cmbMaterie";
            this.cmbMaterie.Size = new System.Drawing.Size(90, 21);
            this.cmbMaterie.Sorted = true;
            this.cmbMaterie.TabIndex = 11;
            // 
            // btnContaValutazioniPerMateria
            // 
            this.btnContaValutazioniPerMateria.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnContaValutazioniPerMateria.Location = new System.Drawing.Point(418, 416);
            this.btnContaValutazioniPerMateria.Name = "btnContaValutazioniPerMateria";
            this.btnContaValutazioniPerMateria.Size = new System.Drawing.Size(300, 35);
            this.btnContaValutazioniPerMateria.TabIndex = 12;
            this.btnContaValutazioniPerMateria.Text = "CONTA PER OGNI MATERIA NUMERO VALUTAZIONI";
            this.btnContaValutazioniPerMateria.UseVisualStyleBackColor = true;
            this.btnContaValutazioniPerMateria.Click += new System.EventHandler(this.btnContaValutazioniPerMateria_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rdbMatematica);
            this.groupBox1.Controls.Add(this.rdbFisica);
            this.groupBox1.Controls.Add(this.rdbChimica);
            this.groupBox1.Location = new System.Drawing.Point(418, 330);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(176, 80);
            this.groupBox1.TabIndex = 13;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Materie";
            // 
            // rdbMatematica
            // 
            this.rdbMatematica.AutoSize = true;
            this.rdbMatematica.Location = new System.Drawing.Point(6, 63);
            this.rdbMatematica.Name = "rdbMatematica";
            this.rdbMatematica.Size = new System.Drawing.Size(95, 17);
            this.rdbMatematica.TabIndex = 2;
            this.rdbMatematica.TabStop = true;
            this.rdbMatematica.Text = "MATEMATICA";
            this.rdbMatematica.UseVisualStyleBackColor = true;
            // 
            // rdbFisica
            // 
            this.rdbFisica.AutoSize = true;
            this.rdbFisica.Location = new System.Drawing.Point(6, 38);
            this.rdbFisica.Name = "rdbFisica";
            this.rdbFisica.Size = new System.Drawing.Size(58, 17);
            this.rdbFisica.TabIndex = 1;
            this.rdbFisica.TabStop = true;
            this.rdbFisica.Text = "FISICA";
            this.rdbFisica.UseVisualStyleBackColor = true;
            // 
            // rdbChimica
            // 
            this.rdbChimica.AutoSize = true;
            this.rdbChimica.Location = new System.Drawing.Point(6, 15);
            this.rdbChimica.Name = "rdbChimica";
            this.rdbChimica.Size = new System.Drawing.Size(69, 17);
            this.rdbChimica.TabIndex = 0;
            this.rdbChimica.TabStop = true;
            this.rdbChimica.Text = "CHIMICA";
            this.rdbChimica.UseVisualStyleBackColor = true;
            // 
            // chk1A
            // 
            this.chk1A.AutoSize = true;
            this.chk1A.Location = new System.Drawing.Point(6, 19);
            this.chk1A.Name = "chk1A";
            this.chk1A.Size = new System.Drawing.Size(39, 17);
            this.chk1A.TabIndex = 14;
            this.chk1A.Text = "1A";
            this.chk1A.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.chk2A);
            this.groupBox2.Controls.Add(this.chk1A);
            this.groupBox2.Location = new System.Drawing.Point(43, 416);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(121, 90);
            this.groupBox2.TabIndex = 14;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Classi";
            // 
            // chk2A
            // 
            this.chk2A.AutoSize = true;
            this.chk2A.Location = new System.Drawing.Point(6, 42);
            this.chk2A.Name = "chk2A";
            this.chk2A.Size = new System.Drawing.Size(39, 17);
            this.chk2A.TabIndex = 15;
            this.chk2A.Text = "2A";
            this.chk2A.UseVisualStyleBackColor = true;
            // 
            // chk2B
            // 
            this.chk2B.AutoSize = true;
            this.chk2B.Location = new System.Drawing.Point(49, 481);
            this.chk2B.Name = "chk2B";
            this.chk2B.Size = new System.Drawing.Size(39, 17);
            this.chk2B.TabIndex = 16;
            this.chk2B.Text = "2B";
            this.chk2B.UseVisualStyleBackColor = true;
            // 
            // btnCercaStudentiClassi
            // 
            this.btnCercaStudentiClassi.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCercaStudentiClassi.Location = new System.Drawing.Point(183, 448);
            this.btnCercaStudentiClassi.Name = "btnCercaStudentiClassi";
            this.btnCercaStudentiClassi.Size = new System.Drawing.Size(219, 35);
            this.btnCercaStudentiClassi.TabIndex = 17;
            this.btnCercaStudentiClassi.Text = "CERCA STUDENTI CLASSI SELEZIONATE";
            this.btnCercaStudentiClassi.UseVisualStyleBackColor = true;
            this.btnCercaStudentiClassi.Click += new System.EventHandler(this.btnCercaStudentiClassi_Click);
            // 
            // nudMin
            // 
            this.nudMin.Location = new System.Drawing.Point(418, 478);
            this.nudMin.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudMin.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nudMin.Name = "nudMin";
            this.nudMin.Size = new System.Drawing.Size(53, 20);
            this.nudMin.TabIndex = 18;
            this.nudMin.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nudMin.ValueChanged += new System.EventHandler(this.nudMin_ValueChanged);
            // 
            // btnContaValutazioniTraDueVoti
            // 
            this.btnContaValutazioniTraDueVoti.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnContaValutazioniTraDueVoti.Location = new System.Drawing.Point(549, 469);
            this.btnContaValutazioniTraDueVoti.Name = "btnContaValutazioniTraDueVoti";
            this.btnContaValutazioniTraDueVoti.Size = new System.Drawing.Size(169, 39);
            this.btnContaValutazioniTraDueVoti.TabIndex = 19;
            this.btnContaValutazioniTraDueVoti.Text = "CONTA VALUTAZIONI TRA DUE VOTI";
            this.btnContaValutazioniTraDueVoti.UseVisualStyleBackColor = true;
            this.btnContaValutazioniTraDueVoti.Click += new System.EventHandler(this.btnContaValutazioniTraDueVoti_Click);
            // 
            // nudMax
            // 
            this.nudMax.Location = new System.Drawing.Point(489, 478);
            this.nudMax.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudMax.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nudMax.Name = "nudMax";
            this.nudMax.Size = new System.Drawing.Size(53, 20);
            this.nudMax.TabIndex = 20;
            this.nudMax.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 583);
            this.Controls.Add(this.nudMax);
            this.Controls.Add(this.btnContaValutazioniTraDueVoti);
            this.Controls.Add(this.nudMin);
            this.Controls.Add(this.btnCercaStudentiClassi);
            this.Controls.Add(this.chk2B);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnContaValutazioniPerMateria);
            this.Controls.Add(this.cmbMaterie);
            this.Controls.Add(this.btnContaVotiMateria);
            this.Controls.Add(this.btnCercaMediaMagMin);
            this.Controls.Add(this.btnCercaStudentiSenzaVoti);
            this.Controls.Add(this.btnContaValutazioneStudenti);
            this.Controls.Add(this.lsbValutazioniStudente);
            this.Controls.Add(this.cmbNominativiStudenti);
            this.Controls.Add(this.btnCercaValutazioniStudente);
            this.Controls.Add(this.dgvValutazioni);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgvStudenti);
            this.Controls.Add(this.label1);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GESTIONE TABELLE";
            this.Load += new System.EventHandler(this.frmMain_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudenti)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvValutazioni)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMax)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvStudenti;
        private System.Windows.Forms.DataGridView dgvValutazioni;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnCercaValutazioniStudente;
        private System.Windows.Forms.ComboBox cmbNominativiStudenti;
        private System.Windows.Forms.ListBox lsbValutazioniStudente;
        private System.Windows.Forms.Button btnContaValutazioneStudenti;
        private System.Windows.Forms.Button btnCercaStudentiSenzaVoti;
        private System.Windows.Forms.Button btnCercaMediaMagMin;
        private System.Windows.Forms.Button btnContaVotiMateria;
        private System.Windows.Forms.ComboBox cmbMaterie;
        private System.Windows.Forms.Button btnContaValutazioniPerMateria;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rdbMatematica;
        private System.Windows.Forms.RadioButton rdbFisica;
        private System.Windows.Forms.RadioButton rdbChimica;
        private System.Windows.Forms.CheckBox chk1A;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox chk2A;
        private System.Windows.Forms.CheckBox chk2B;
        private System.Windows.Forms.Button btnCercaStudentiClassi;
        private System.Windows.Forms.NumericUpDown nudMin;
        private System.Windows.Forms.Button btnContaValutazioniTraDueVoti;
        private System.Windows.Forms.NumericUpDown nudMax;
    }
}

