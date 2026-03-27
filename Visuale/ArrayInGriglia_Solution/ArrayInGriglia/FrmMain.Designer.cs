namespace ArrayInGriglia
{
    partial class FrmMain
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
            this.DgvVettore = new System.Windows.Forms.DataGridView();
            this.dgvmatrici = new System.Windows.Forms.DataGridView();
            this.btn1 = new System.Windows.Forms.Button();
            this.dgvPartiti = new System.Windows.Forms.DataGridView();
            this.btn2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.DgvVettore)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvmatrici)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPartiti)).BeginInit();
            this.SuspendLayout();
            // 
            // DgvVettore
            // 
            this.DgvVettore.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgvVettore.Location = new System.Drawing.Point(66, 60);
            this.DgvVettore.Name = "DgvVettore";
            this.DgvVettore.Size = new System.Drawing.Size(111, 150);
            this.DgvVettore.TabIndex = 0;
            // 
            // dgvmatrici
            // 
            this.dgvmatrici.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvmatrici.Location = new System.Drawing.Point(390, 60);
            this.dgvmatrici.Name = "dgvmatrici";
            this.dgvmatrici.Size = new System.Drawing.Size(214, 150);
            this.dgvmatrici.TabIndex = 1;
            this.dgvmatrici.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // btn1
            // 
            this.btn1.Location = new System.Drawing.Point(623, 60);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(134, 29);
            this.btn1.TabIndex = 2;
            this.btn1.Text = "Cercare il Sindaco";
            this.btn1.UseVisualStyleBackColor = true;
            this.btn1.Click += new System.EventHandler(this.btn1_Click);
            // 
            // dgvPartiti
            // 
            this.dgvPartiti.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPartiti.Location = new System.Drawing.Point(228, 60);
            this.dgvPartiti.Name = "dgvPartiti";
            this.dgvPartiti.Size = new System.Drawing.Size(111, 150);
            this.dgvPartiti.TabIndex = 3;
            this.dgvPartiti.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPartiti_CellContentClick);
            // 
            // btn2
            // 
            this.btn2.Location = new System.Drawing.Point(623, 106);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(134, 37);
            this.btn2.TabIndex = 4;
            this.btn2.Text = "Cercare il Partito con più voti\r\n";
            this.btn2.UseVisualStyleBackColor = true;
            this.btn2.Click += new System.EventHandler(this.btn2_Click);
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn2);
            this.Controls.Add(this.dgvPartiti);
            this.Controls.Add(this.btn1);
            this.Controls.Add(this.dgvmatrici);
            this.Controls.Add(this.DgvVettore);
            this.Name = "FrmMain";
            this.Text = "Array In Griglia";
            this.Load += new System.EventHandler(this.FrmMain_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DgvVettore)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvmatrici)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPartiti)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView DgvVettore;
        private System.Windows.Forms.DataGridView dgvmatrici;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.DataGridView dgvPartiti;
        private System.Windows.Forms.Button btn2;
    }
}

