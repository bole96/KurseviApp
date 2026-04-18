using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kursevi
{
    public partial class frmKursevi : Form
    {
        frmUnosKursa frm;
        Stack<Kurs> stekKurseva;
        public frmKursevi()
        {
            InitializeComponent();
            stekKurseva = new Stack<Kurs>();
        }

        public void PrikazListBox()
        {
            listBox1.Items.Clear();
            double ukCena = 0;
            foreach(Kurs k in stekKurseva)
            {
                listBox1.Items.Add(k);
                ukCena += k.CenaKursa;
            }
            tbUkCena.Text = ukCena.ToString();
        }

        public void AzurirajKombbo()
        {
            comboBox1.Items.Clear();
            foreach(Kurs k in stekKurseva)
            {
                if (!comboBox1.Items.Contains(k.BrPolaznika))
                {
                    comboBox1.Items.Add(k.BrPolaznika);
                }
            }
            if (comboBox1.Items.Count > 0)
            {
                comboBox1.SelectedIndex = 0;
            }
        }




        private void BtnKreiraj_Click(object sender, EventArgs e)
        {
            frm = new frmUnosKursa();
            if(frm.ShowDialog() == DialogResult.OK)
            {
                stekKurseva.Push(frm.kurs);
                PrikazListBox();
                AzurirajKombbo();
            }
        }





        private void BtnUkloni_Click(object sender, EventArgs e)
        {
            if(stekKurseva.Count > 0)
            {
                stekKurseva.Pop();
                PrikazListBox();
                AzurirajKombbo();
            }
            else
            {
                MessageBox.Show("Nema unetih kurseva!", "Obavestenje!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }





        private void BtnPrikazi_Click(object sender, EventArgs e)
        {
            if(listBox1.SelectedItem != null)
            {
                Kurs kurs = listBox1.SelectedItem as Kurs;
                FrmDetaljiKursa detalji = new FrmDetaljiKursa(kurs);
                detalji.Show();
            }
            else
            {
                MessageBox.Show("Nije selektovan kurs!", "Obavestenje!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }




        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int brojKurseva = 0;
            int broj = (int)comboBox1.SelectedItem;
            foreach(Kurs k in stekKurseva)
            {
                if(broj == k.BrPolaznika)
                {
                    brojKurseva++;
                }
            }
            tbBrojKurs.Text = brojKurseva.ToString();
        }





        private void frmKursevi_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult rez = MessageBox.Show("Da li ste zavrsili sve kurseve?", "Potvrda!", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if(rez == DialogResult.OK)
            {
                stekKurseva.Clear();
                MessageBox.Show("Svi kursevi su zavrseni!", "Obavestenje!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                e.Cancel = true;
            }
        }

        private void frmKursevi_Load(object sender, EventArgs e)
        {
            tbBrojKurs.Text = "0";
        }
    }
}
