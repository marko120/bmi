using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bmi
{
    public class Diak
    {
        public string Nev { get; set; }
        public int Eletkor { get; set; }
        public double Magassag { get; set; }
        public double Testsuly { get; set; }
        public Diak(string nev, int eletkor, double magassag, double testsuly)
        {
            Nev = nev;
            Eletkor = eletkor;
            Magassag = magassag;
            Testsuly = testsuly;
        }
        public override string ToString()
        {
            return $"{Nev}, {Eletkor} éves, {Magassag} cm, {Testsuly} kg";
        }
        public string Bmi()
        {
            double magassagM = Magassag / 100.0;
            double bmi = Testsuly / (magassagM * magassagM);
            if (bmi < 18.5)
            {
                return "sovány";
            }
            else if (bmi >= 18.5 && bmi < 25)
            {
                return "normál";
            }
            else if (bmi >= 25 && bmi < 30)
            {
                return "túlsúlyos";
            }
            else
            {
                return "elhízott";
            }
           
        }
       
    }
}

