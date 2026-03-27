namespace Forza_4
{
    partial class FormMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvCampo = new System.Windows.Forms.DataGridView();
            this.btn1 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btnGioca = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCampo)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvCampo
            // 
            this.dgvCampo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCampo.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvCampo.Location = new System.Drawing.Point(0, 0);
            this.dgvCampo.Name = "dgvCampo";
            this.dgvCampo.Size = new System.Drawing.Size(521, 308);
            this.dgvCampo.TabIndex = 0;
            // 
            // btn1
            // 
            this.btn1.Location = new System.Drawing.Point(6, 314);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(43, 44);
            this.btn1.TabIndex = 1;
            this.btn1.Tag = "0";
            this.btn1.UseVisualStyleBackColor = true;
            this.btn1.Click += new System.EventHandler(this.btn_Click);
            // 
            // btn2
            // 
            this.btn2.Location = new System.Drawing.Point(57, 314);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(43, 44);
            this.btn2.TabIndex = 2;
            this.btn2.Tag = "1";
            this.btn2.UseVisualStyleBackColor = true;
            this.btn2.Click += new System.EventHandler(this.btn_Click);
            // 
            // btn3
            // 
            this.btn3.Location = new System.Drawing.Point(106, 314);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(43, 44);
            this.btn3.TabIndex = 3;
            this.btn3.Tag = "2";
            this.btn3.UseVisualStyleBackColor = true;
            this.btn3.Click += new System.EventHandler(this.btn_Click);
            // 
            // btn4
            // 
            this.btn4.Location = new System.Drawing.Point(155, 314);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(43, 44);
            this.btn4.TabIndex = 4;
            this.btn4.Tag = "3";
            this.btn4.UseVisualStyleBackColor = true;
            this.btn4.Click += new System.EventHandler(this.btn_Click);
            // 
            // btn5
            // 
            this.btn5.Location = new System.Drawing.Point(204, 314);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(43, 44);
            this.btn5.TabIndex = 5;
            this.btn5.Tag = "4";
            this.btn5.UseVisualStyleBackColor = true;
            this.btn5.Click += new System.EventHandler(this.btn_Click);
            // 
            // btn6
            // 
            this.btn6.Location = new System.Drawing.Point(253, 314);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(43, 44);
            this.btn6.TabIndex = 6;
            this.btn6.Tag = "5";
            this.btn6.UseVisualStyleBackColor = true;
            this.btn6.Click += new System.EventHandler(this.btn_Click);
            // 
            // btn7
            // 
            this.btn7.Location = new System.Drawing.Point(305, 314);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(43, 44);
            this.btn7.TabIndex = 7;
            this.btn7.Tag = "6";
            this.btn7.UseVisualStyleBackColor = true;
            this.btn7.Click += new System.EventHandler(this.btn_Click);
            // 
            // btnGioca
            // 
            this.btnGioca.Location = new System.Drawing.Point(6, 364);
            this.btnGioca.Name = "btnGioca";
            this.btnGioca.Size = new System.Drawing.Size(342, 23);
            this.btnGioca.TabIndex = 8;
            this.btnGioca.Text = "GIOCA";
            this.btnGioca.UseVisualStyleBackColor = true;
            this.btnGioca.Click += new System.EventHandler(this.btnGioca_Click);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(521, 389);
            this.Controls.Add(this.btnGioca);
            this.Controls.Add(this.btn7);
            this.Controls.Add(this.btn6);
            this.Controls.Add(this.btn5);
            this.Controls.Add(this.btn4);
            this.Controls.Add(this.btn3);
            this.Controls.Add(this.btn2);
            this.Controls.Add(this.btn1);
            this.Controls.Add(this.dgvCampo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.Text = "Forza 4";
            this.Load += new System.EventHandler(this.FormMain_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCampo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvCampo;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btnGioca;
    }
}