using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekt
{
    internal class Kolcsonzes
    {
        string tarsasjatek;
        string kolcsonzoNev;
        DateTime kolcsDatum, visszaDatum;

        public string Tarsasjatek { get { return tarsasjatek; } set { tarsasjatek = value; } }
        public string KolcsonzoNev { get { return kolcsonzoNev; } set { kolcsonzoNev = value; } }
        public DateTime KolcsDatum
        {
            get { return visszaDatum; }
            set
            {
                if (value >= visszaDatum)
                {
                    throw new InvalidDatumException("A kölcsönzés dátuma nem lehet késöbb mint a határidő dátuma");
                }
                else
                {
                    visszaDatum = value;
                }
                
            }
        }
        public DateTime VisszaDatum 
        { 
            get { return visszaDatum; } 
            set
            {
                if(value <= kolcsDatum)
                {
                    throw new InvalidDatumException("A visszahozási határidő nem lehet korábban a kölcsönzés dátumánál");
                }
                else
                {
                    visszaDatum = value;
                }
            }
        }

        public Kolcsonzes(string tarsasjatek, string kolcsonzoNev, DateTime kolcsDatum, DateTime visszaDatum)
        {
            if (kolcsDatum >= visszaDatum)
            {
                throw new InvalidDatumException("A kölcsönzési dátumnak korrábinak kell lennie, mint a határidőnek");
            }
            this.tarsasjatek = tarsasjatek;
            this.kolcsonzoNev = kolcsonzoNev;
            this.kolcsDatum = kolcsDatum;
            this.visszaDatum = visszaDatum;
        }
        public string KiIr()
        {
            return $"{tarsasjatek}: Kölcsönző neve: {kolcsonzoNev}\nKölcsönzés dátuma: {kolcsDatum.Year}.{kolcsDatum.Month}.{kolcsDatum.Day}\nVisszahozás határideje: {visszaDatum.Year}.{visszaDatum.Month}.{visszaDatum.Day}";
        }
    }
}
