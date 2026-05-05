using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekt
{
    internal class Tarsasjatek : IKolcsonozheto
    {
        string nev, tipus;
        int jatekosSzam;
        bool kolcsonozve;

        public string Nev { get { return nev; } set { nev = value; } }
        public string Tipus { get { return tipus; } set { tipus = value; } }
        public int JatekosSzam
        {
            get { return jatekosSzam; }
            set
            {
                if (value >= 0)
                {
                    jatekosSzam = value;
                }
            }
        }
        public bool Kolcsonozve { get { return kolcsonozve; } set { kolcsonozve = value; } }

        public Tarsasjatek(string nev, string tipus, int jatekosSzam, bool kolcsonozve)
        {
            this.nev = nev;
            this.tipus = tipus;
            this.jatekosSzam = jatekosSzam;
            this.kolcsonozve = kolcsonozve;
        }

        public virtual string KiIr()
        {
            return $"{nev}:\n{tipus}\nJátékosszám: {jatekosSzam}\nKölcsönözve: {kolcsonozve}";
        }
        public string KolcsonzoInfo(Kolcsonzes[] tomb)
        {
            if (kolcsonozve)
            {
                int x = 0;
                for (int i = 0; i < tomb.Length; i++)
                {
                    if (tomb[i] != null && tomb[i].Tarsasjatek == nev)
                    {
                        x = i; break;
                    }
                }
                return tomb[x].KiIr();
            }
            else
            {
                return $"{nev} Nincs kölcsönözve";
            }
        }
        public Kolcsonzes Kolcsonoz(string kolcsNev, DateTime kolcsDatum, DateTime hatarido)
        {
            if (!kolcsonozve)
            {
                Kolcsonzes kolcs = new Kolcsonzes(nev, kolcsNev, kolcsDatum, hatarido);
                Kolcsonozve = true;
                return kolcs;
            }
            else
            {
                return null;
            }
        }
        public bool Visszavesz()
        {
            if (kolcsonozve)
            {
                kolcsonozve = false;
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
