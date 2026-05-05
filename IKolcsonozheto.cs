using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekt
{
    internal interface IKolcsonozheto
    {
        Kolcsonzes Kolcsonoz(string kolcsNev, DateTime kolcsDatum, DateTime hatarido);
        bool Visszavesz();
        string KolcsonzoInfo(Kolcsonzes[] tomb);
    }
}
