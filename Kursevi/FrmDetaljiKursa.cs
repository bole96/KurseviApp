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
    public partial class FrmDetaljiKursa : Form
    {
        Kurs kurs;
        public FrmDetaljiKursa(Kurs kurs)
        {
            InitializeComponent();
            this.kurs = kurs;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public double VratiPopust()
        {
            double popust = 0;
            int broj = (int)kurs.BrPolaznika;
            if (broj >= 10 && broj <= 15)
            {
                popust = 40;
            }
            else if (broj >= 7 && broj <= 9)
            {
                popust = 25;
            }
            else if (broj >= 4 && broj <= 6)
            {
                popust = 15;
            }
            else if (broj >= 2 && broj <= 3)
            {
                popust = 5;
            }
            else if (broj == 1)
            {
                popust = 0;
            }
            return popust;
        }

        private void FrmDetaljiKursa_Load(object sender, EventArgs e)
        {
            textBox1.Text = $"Naziv kursa: {kurs.Naziv}\r\n\r\nOblast: {kurs.Oblast}\r\n\r\nBroj polaznika: {kurs.BrPolaznika}\r\n\r\nCena kursa: {kurs.CenaKursa}\r\n\r\nPrimenjen popust: {VratiPopust()}%\r\n\r\n";
        }
    }
}
