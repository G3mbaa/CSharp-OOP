using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekt
{
    internal class PartiJatek : Tarsasjatek
    {
        int nepszeruseg;

        public int Nepszeruseg { get { return nepszeruseg; } set { nepszeruseg = value; } }

        public PartiJatek(string nev, int jatekosSzam, int nepszeruseg, bool kolcsonozve) : base(nev, "Partijáték", jatekosSzam, kolcsonozve)
        {
            this.nepszeruseg = nepszeruseg;
        }

        public override string KiIr()
        {
            return base.KiIr() + $"\nÉrtékelés: {nepszeruseg}/10";
        }
    }
}
