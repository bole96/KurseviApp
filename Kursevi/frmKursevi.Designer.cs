namespace Kursevi
{
    partial class frmKursevi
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.BtnKreiraj = new System.Windows.Forms.Button();
            this.BtnUkloni = new System.Windows.Forms.Button();
            this.BtnPrikazi = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.tbBrojKurs = new System.Windows.Forms.TextBox();
            this.tbUkCena = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(25, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Lista kurseva:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(526, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(128, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Filtriraj po broju polaznika:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(526, 101);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Broj kurseva:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(526, 181);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 13);
            this.label4.TabIndex = 0;
            this.label4.Text = "Ukupna cena:";
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(28, 53);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(471, 238);
            this.listBox1.TabIndex = 1;
            // 
            // BtnKreiraj
            // 
            this.BtnKreiraj.Location = new System.Drawing.Point(28, 320);
            this.BtnKreiraj.Name = "BtnKreiraj";
            this.BtnKreiraj.Size = new System.Drawing.Size(140, 40);
            this.BtnKreiraj.TabIndex = 2;
            this.BtnKreiraj.Text = "Kreiraj kurs";
            this.BtnKreiraj.UseVisualStyleBackColor = true;
            this.BtnKreiraj.Click += new System.EventHandler(this.BtnKreiraj_Click);
            // 
            // BtnUkloni
            // 
            this.BtnUkloni.Location = new System.Drawing.Point(193, 320);
            this.BtnUkloni.Name = "BtnUkloni";
            this.BtnUkloni.Size = new System.Drawing.Size(140, 40);
            this.BtnUkloni.TabIndex = 2;
            this.BtnUkloni.Text = "Ukloni kurs";
            this.BtnUkloni.UseVisualStyleBackColor = true;
            this.BtnUkloni.Click += new System.EventHandler(this.BtnUkloni_Click);
            // 
            // BtnPrikazi
            // 
            this.BtnPrikazi.Location = new System.Drawing.Point(359, 320);
            this.BtnPrikazi.Name = "BtnPrikazi";
            this.BtnPrikazi.Size = new System.Drawing.Size(140, 40);
            this.BtnPrikazi.TabIndex = 2;
            this.BtnPrikazi.Text = "Prikazi detalje";
            this.BtnPrikazi.UseVisualStyleBackColor = true;
            this.BtnPrikazi.Click += new System.EventHandler(this.BtnPrikazi_Click);
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(529, 53);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 21);
            this.comboBox1.TabIndex = 3;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // tbBrojKurs
            // 
            this.tbBrojKurs.Location = new System.Drawing.Point(529, 139);
            this.tbBrojKurs.Name = "tbBrojKurs";
            this.tbBrojKurs.ReadOnly = true;
            this.tbBrojKurs.Size = new System.Drawing.Size(121, 20);
            this.tbBrojKurs.TabIndex = 4;
            // 
            // tbUkCena
            // 
            this.tbUkCena.Location = new System.Drawing.Point(529, 219);
            this.tbUkCena.Name = "tbUkCena";
            this.tbUkCena.ReadOnly = true;
            this.tbUkCena.Size = new System.Drawing.Size(121, 20);
            this.tbUkCena.TabIndex = 4;
            // 
            // frmKursevi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(681, 428);
            this.Controls.Add(this.tbUkCena);
            this.Controls.Add(this.tbBrojKurs);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.BtnPrikazi);
            this.Controls.Add(this.BtnUkloni);
            this.Controls.Add(this.BtnKreiraj);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frmKursevi";
            this.Text = "Evidencija kurseva";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmKursevi_FormClosing);
            this.Load += new System.EventHandler(this.frmKursevi_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button BtnKreiraj;
        private System.Windows.Forms.Button BtnUkloni;
        private System.Windows.Forms.Button BtnPrikazi;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TextBox tbBrojKurs;
        private System.Windows.Forms.TextBox tbUkCena;
    }
}

