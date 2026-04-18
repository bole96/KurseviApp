using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursevi
{
    public class Kurs
    {
        private string naziv;
        private int brPolaznika;
        private string oblast;
        private double cenaKursa;

        public string Naziv { get => naziv; set => naziv = value; }
        public int BrPolaznika { get => brPolaznika; set => brPolaznika = value; }
        public string Oblast { get => oblast; set => oblast = value; }
        public double CenaKursa { get => cenaKursa; set => cenaKursa = value; }

        public override string ToString()
        {
            return $"Naziv kursa: {naziv}, Oblast: {oblast}, Broj polaznika: {brPolaznika}\r\n\r\n";
        }

    }
}
