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
       
    }
}
