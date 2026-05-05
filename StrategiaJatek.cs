using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekt
{
    internal class StrategiaJatek : Tarsasjatek
    {
        string jatekosSzint;

        public string JatekosSzint { get { return jatekosSzint; } set { jatekosSzint = value; } }

        public StrategiaJatek(string nev, int jatekosSzam, string jatekosSzint, bool kolcsonozve) : base(nev, "Stratégia játék", jatekosSzam, kolcsonozve)
        {
            this.jatekosSzint = jatekosSzint;
        }
        public override string KiIr()
        {
            return base.KiIr() + $"\nJátékosszint: {jatekosSzint}";
        }
    }
}
