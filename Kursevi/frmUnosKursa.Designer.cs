namespace Kursevi
{
    partial class frmUnosKursa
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbNaziv = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbProgramiranje = new System.Windows.Forms.RadioButton();
            this.rbBaze = new System.Windows.Forms.RadioButton();
            this.rbDizajn = new System.Windows.Forms.RadioButton();
            this.rbMreze = new System.Windows.Forms.RadioButton();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.BtnUnos = new System.Windows.Forms.Button();
            this.BtnPonisti = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(28, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Naziv kursa:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(28, 240);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Broj polaznika:";
            // 
            // tbNaziv
            // 
            this.tbNaziv.Location = new System.Drawing.Point(31, 61);
            this.tbNaziv.Name = "tbNaziv";
            this.tbNaziv.Size = new System.Drawing.Size(402, 20);
            this.tbNaziv.TabIndex = 1;
            this.tbNaziv.Validating += new System.ComponentModel.CancelEventHandler(this.tbNaziv_Validating);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbMreze);
            this.groupBox1.Controls.Add(this.rbDizajn);
            this.groupBox1.Controls.Add(this.rbBaze);
            this.groupBox1.Controls.Add(this.rbProgramiranje);
            this.groupBox1.Location = new System.Drawing.Point(31, 102);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(402, 121);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Oblast";
            // 
            // rbProgramiranje
            // 
            this.rbProgramiranje.AutoSize = true;
            this.rbProgramiranje.Checked = true;
            this.rbProgramiranje.Location = new System.Drawing.Point(6, 19);
            this.rbProgramiranje.Name = "rbProgramiranje";
            this.rbProgramiranje.Size = new System.Drawing.Size(89, 17);
            this.rbProgramiranje.TabIndex = 0;
            this.rbProgramiranje.TabStop = true;
            this.rbProgramiranje.Text = "Programiranje";
            this.rbProgramiranje.UseVisualStyleBackColor = true;
            // 
            // rbBaze
            // 
            this.rbBaze.AutoSize = true;
            this.rbBaze.Location = new System.Drawing.Point(6, 42);
            this.rbBaze.Name = "rbBaze";
            this.rbBaze.Size = new System.Drawing.Size(97, 17);
            this.rbBaze.TabIndex = 0;
            this.rbBaze.Text = "Baze podataka";
            this.rbBaze.UseVisualStyleBackColor = true;
            // 
            // rbDizajn
            // 
            this.rbDizajn.AutoSize = true;
            this.rbDizajn.Location = new System.Drawing.Point(6, 65);
            this.rbDizajn.Name = "rbDizajn";
            this.rbDizajn.Size = new System.Drawing.Size(74, 17);
            this.rbDizajn.TabIndex = 0;
            this.rbDizajn.Text = "Veb dizajn";
            this.rbDizajn.UseVisualStyleBackColor = true;
            // 
            // rbMreze
            // 
            this.rbMreze.AutoSize = true;
            this.rbMreze.Location = new System.Drawing.Point(6, 88);
            this.rbMreze.Name = "rbMreze";
            this.rbMreze.Size = new System.Drawing.Size(114, 17);
            this.rbMreze.TabIndex = 0;
            this.rbMreze.Text = "Racunarske mreze";
            this.rbMreze.UseVisualStyleBackColor = true;
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(31, 275);
            this.numericUpDown1.Maximum = new decimal(new int[] {
            15,
            0,
            0,
            0});
            this.numericUpDown1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(91, 20);
            this.numericUpDown1.TabIndex = 3;
            this.numericUpDown1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // BtnUnos
            // 
            this.BtnUnos.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.BtnUnos.Location = new System.Drawing.Point(183, 309);
            this.BtnUnos.Name = "BtnUnos";
            this.BtnUnos.Size = new System.Drawing.Size(106, 39);
            this.BtnUnos.TabIndex = 4;
            this.BtnUnos.Text = "Unos";
            this.BtnUnos.UseVisualStyleBackColor = true;
            this.BtnUnos.Click += new System.EventHandler(this.BtnUnos_Click);
            // 
            // BtnPonisti
            // 
            this.BtnPonisti.Location = new System.Drawing.Point(295, 309);
            this.BtnPonisti.Name = "BtnPonisti";
            this.BtnPonisti.Size = new System.Drawing.Size(106, 39);
            this.BtnPonisti.TabIndex = 4;
            this.BtnPonisti.Text = "Ponisti";
            this.BtnPonisti.UseVisualStyleBackColor = true;
            this.BtnPonisti.Click += new System.EventHandler(this.BtnPonisti_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // frmUnosKursa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(470, 393);
            this.Controls.Add(this.BtnPonisti);
            this.Controls.Add(this.BtnUnos);
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.tbNaziv);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frmUnosKursa";
            this.Text = "Unos novog kursa";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbNaziv;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbMreze;
        private System.Windows.Forms.RadioButton rbDizajn;
        private System.Windows.Forms.RadioButton rbBaze;
        private System.Windows.Forms.RadioButton rbProgramiranje;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Button BtnUnos;
        private System.Windows.Forms.Button BtnPonisti;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}