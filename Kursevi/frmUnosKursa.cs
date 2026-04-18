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
    public partial class frmUnosKursa : Form
    {
        public Kurs kurs;
        public frmUnosKursa()
        {
            InitializeComponent();
        }

        public string VratiOblast()
        {
            string oblast = "";
            foreach(RadioButton rb in groupBox1.Controls)
            {
                if (rb.Checked)
                {
                    oblast = rb.Text;
                }
            }
            return oblast;
        }

        
        public double VratiCenu()
        {
            double cena = 5000;
            int broj = (int)numericUpDown1.Value;
            if(broj >= 10 && broj <= 15)
            {
                cena *= 0.6;
            }
            else if(broj >= 7 && broj <= 9)
            {
                cena *= 0.75;
            }
            else if (broj >= 4 && broj <= 6)
            {
                cena *= 0.85;
            }
            else if (broj >= 2 && broj <= 3)
            {
                cena *= 0.95;
            }
            else if (broj == 1)
            {
                cena = 5000;
            }
            return cena;
        }



        private void BtnUnos_Click(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(tbNaziv.Text) && !String.IsNullOrEmpty(VratiOblast()))
            {
                kurs = new Kurs();
                kurs.Naziv = tbNaziv.Text;
                kurs.Oblast = VratiOblast();
                kurs.BrPolaznika = (int)numericUpDown1.Value;
                kurs.CenaKursa = VratiCenu();
                MessageBox.Show("Uspesno uneto!","Obavestenje!",MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                this.Activate();
            }
        }



        private void BtnPonisti_Click(object sender, EventArgs e)
        {
            tbNaziv.Clear();
            rbProgramiranje.Checked = true;
            numericUpDown1.Value = numericUpDown1.Minimum;
        }



        private void tbNaziv_Validating(object sender, CancelEventArgs e)
        {
            if (String.IsNullOrEmpty(tbNaziv.Text))
            {
                errorProvider1.SetError(tbNaziv, "Polje je obavezno!");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(tbNaziv, "");
                e.Cancel = false;
            }
        }




    }
}
