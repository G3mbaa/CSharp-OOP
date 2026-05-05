using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Projekt
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string file = "tarsasjatek_kolcsonzes.txt";
            int menu = -1;
            Tarsasjatek[] jatekTomb = null;
            Kolcsonzes[] kolcsonTomb = null;

            if (File.Exists(file))
            {
                jatekTomb = TarsasjatekTombosites(file);
                kolcsonTomb = KolcsonzesTombosites(file, jatekTomb);
            }

            do
            {
                Console.Clear();
                Console.WriteLine("---Társasjáték Kölcsönzés Kezelő---");
                Console.WriteLine("1 - Társasjátékok listázása");
                Console.WriteLine("2 - Kölcsönzések listázása");
                Console.WriteLine("3 - Új Társasjáték felvitele");
                Console.WriteLine("4 - Társasjáték kölcsönzése");
                Console.WriteLine("5 - Kölcsönzés törlése");
                Console.WriteLine("6 - Adatok módosítása");
                Console.WriteLine("0 - Kilépés");

                menu = int.Parse(Console.ReadLine());
                switch(menu)
                {
                    case 1:
                        Console.Clear();
                        if (jatekTomb != null)
                        {
                            for (int i = 0; i < jatekTomb.Length; i++)
                            {
                                Console.WriteLine(jatekTomb[i].KiIr() + "\n");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Nincs társasjáték a rendszerben");
                        }
                        Console.ReadLine();
                        break;

                    case 2:
                        Console.Clear();
                        if (jatekTomb != null)
                        {
                            for (int i = 0; i < jatekTomb.Length; i++)
                            {
                                Console.WriteLine(jatekTomb[i].KolcsonzoInfo(kolcsonTomb) + "\n");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Nincs kölcsönzés a rendszerben");
                        }
                        Console.ReadLine();
                        break;

                    case 3:
                        Console.Clear();
                        string sor = "0;";
                        Console.WriteLine("Társasjáték neve:");
                        sor += Console.ReadLine() + ';';

                        int menu2 = 0;
                        do
                        {
                            Console.WriteLine("Válasszon típust:\n1 - Partijáték\n2 - Stratégia játék\n3 - Saját");
                            menu2 = int.Parse(Console.ReadLine());
                            if(menu2 == 1)
                            {
                                sor += "Partijáték;";
                                Console.WriteLine("Tizes skálán mennyire értékelik?");
                                sor += Console.ReadLine() + ';';
                                break;
                            }
                            else if (menu2 == 2)
                            {
                                sor += "Stratégia játék;";
                                Console.WriteLine("Adja meg a játékos szintet");
                                sor += Console.ReadLine() + ';';
                                break;
                            }else if (menu2 == 3)
                            {
                                Console.WriteLine("Adja meg a típust");
                                sor += Console.ReadLine() + ';';
                                break;
                            }
                        } while (true);

                        Console.WriteLine("Játékosok száma:");
                        sor += Console.ReadLine() + ';';
                        sor += "false";

                        if (jatekTomb != null)
                        {
                            Mentes(file, jatekTomb, kolcsonTomb);
                        }
                        StreamWriter f = new StreamWriter(file, true);
                        f.WriteLine(sor);
                        f.Close();
                        jatekTomb = TarsasjatekTombosites(file);
                        kolcsonTomb = KolcsonzesTombosites(file, jatekTomb);
                        break;

                    case 4:
                        Console.Clear();
                        int index4;
                        string[] adat = new string[3];
                        Console.WriteLine("Válassza ki melyik játékot szeretné kölcsönözni:\n");
                        for (int i = 0; i < jatekTomb.Length; i++)
                        {
                            Console.WriteLine($"{i} - {jatekTomb[i].Nev}");
                        }
                        index4 = int.Parse( Console.ReadLine() );

                        if (!jatekTomb[index4].Kolcsonozve)
                        {
                            Console.WriteLine("Adja meg a nevét");
                            adat[0] = Console.ReadLine();
                            Console.WriteLine("Adja meg a dátumot (YYYY.MM.DD)");
                            adat[1] = Console.ReadLine();
                            Console.WriteLine("Adja meg a visszahozási határidőt");
                            adat[2] = Console.ReadLine();
                            try
                            {
                                kolcsonTomb[index4] = jatekTomb[index4].Kolcsonoz(adat[0], DateTime.Parse(adat[1]), DateTime.Parse(adat[2]));
                                Mentes(file, jatekTomb, kolcsonTomb);
                            }
                            catch (InvalidDatumException)
                            {
                                Console.WriteLine("Sikertelen kölcsönzés, a visszahozási határidő nem lehet elöbb, mint a kölcsönzés dátuma");
                                Console.ReadLine();
                            }
                            catch (FormatException)
                            {
                                Console.WriteLine("Sikertelen kölcsönzés, valamelyik dátumot rossz formátumban adta meg");
                                Console.ReadLine();
                            }
                        }
                        else
                        {
                            Console.WriteLine("A játék már kölcsönözve van");
                            Console.ReadLine();
                        }
                        break;

                    case 5:
                        Console.Clear();
                        Console.WriteLine("Melyik kölcsönzést akarja törölni?\n");
                        int index5;
                        for (int i = 0; i < jatekTomb.Length; i++)
                        {
                            if (jatekTomb[i].Kolcsonozve)
                            {
                                Console.WriteLine($"{i} - {jatekTomb[i].KolcsonzoInfo(kolcsonTomb)}\n");
                            }
                        }
                        index5 = int.Parse(Console.ReadLine());
                        if (jatekTomb[index5].Visszavesz())
                        {
                            kolcsonTomb[index5] = null;
                        }
                        Mentes(file, jatekTomb, kolcsonTomb);

                        break;

                    case 6:
                        Console.Clear();
                        int index6 = 0;
                        Console.WriteLine("Játékot vagy kölcsönzés akar módosítani?");
                        Console.WriteLine("1 - Társasjáték");
                        Console.WriteLine("2 - Kölcsönzés");
                        index6 = int.Parse( Console.ReadLine() );
                        Console.Clear();

                        if(index6 == 1)
                        {
                            Console.WriteLine("Melyik játkot akarja módosítani?");
                            for(int i = 0; i < jatekTomb.Length; i++)
                            {
                                Console.WriteLine(i + " - " + jatekTomb[i].KiIr() + "\n");
                            }
                            index6 = int.Parse( Console.ReadLine() );
                            JatekEdit(ref jatekTomb[index6], kolcsonTomb[index6]);
                            Mentes(file, jatekTomb, kolcsonTomb);
                        }else if(index6 == 2)
                        {
                            Console.WriteLine("Melyik kölcsönzést akarja módosítani?");
                            for(int i = 0; i < jatekTomb.Length; i++)
                            {
                                if (jatekTomb[i].Kolcsonozve)
                                {
                                    Console.WriteLine($"{i} - {jatekTomb[i].KolcsonzoInfo(kolcsonTomb)}\n");
                                }
                            }
                            index6 = int.Parse(Console.ReadLine());
                            KolcsonEdit(kolcsonTomb[index6]);
                            Mentes(file, jatekTomb, kolcsonTomb);
                        }
                        

                        break;
                }

            } while (menu != 0);
        }

        static int[] SorSum(string file)
        {
            if(File.Exists(file))
            {
                StreamReader f = new StreamReader(file);
                int jatekSor = 0;
                int kolcsonSor = 0;
                int[] sorok = new int[2];
                while(!f.EndOfStream)
                {
                    if (f.ReadLine()[0] == '0')
                    {
                        jatekSor++;
                    }
                    else
                    {
                        kolcsonSor++;
                    }
                }
                sorok[0] = jatekSor;
                sorok[1] = kolcsonSor;
                f.Close();
                return sorok;
            }
            else
            {
                return null;
            }
        }// Megszámolja a fálj sorait, a tömb első eleme a társasjátékokat tartalmazó sorok száma, a második a kölcsönök
        static Tarsasjatek[] TarsasjatekTombosites(string file)
        {
            if(File.Exists(file))
            {
                Tarsasjatek[] tomb = new Tarsasjatek[SorSum(file)[0]];
                StreamReader f = new StreamReader(file);
                string[] sor;
                int i = 0;
                while(!f.EndOfStream)
                {
                    sor = f.ReadLine().Split(';');
                    if (int.Parse(sor[0]) == 0)
                    {
                        if (sor[2] == "Partijáték")
                        {
                            tomb[i] = new PartiJatek(sor[1], int.Parse(sor[4]), int.Parse(sor[3]), bool.Parse(sor[5]));
                            i++;
                        }
                        else if (sor[2] == "Stratégia játék")
                        {
                            tomb[i] = new StrategiaJatek(sor[1], int.Parse(sor[4]), sor[3], bool.Parse(sor[5]));
                            i++;
                        }
                        else
                        {
                            tomb[i] = new Tarsasjatek(sor[1], sor[2], int.Parse(sor[3]), bool.Parse(sor[4]));
                            i++;
                        }
                    }
                }
                f.Close();
                return tomb;
            }
            else
            {
                return null;
            }
        }// Létrehozza a társasjáték objektumtömböt
        static Kolcsonzes[] KolcsonzesTombosites(string file, Tarsasjatek[] jatekTomb)

        {
            if(File.Exists(file))
            {
                StreamReader f = new StreamReader(file);
                string[] sor;
                Kolcsonzes[] kolcsonTomb = new Kolcsonzes[jatekTomb.Length];
                while(!f.EndOfStream)
                {
                    sor = f.ReadLine().Split(';');
                    if (int.Parse(sor[0]) == 1)
                    {
                        for (int i = 0; i < jatekTomb.Length; i++)
                        {
                            if (sor[1] == jatekTomb[i].Nev)
                            {
                                kolcsonTomb[i] = new Kolcsonzes(sor[1], sor[2], DateTime.Parse(sor[3]), DateTime.Parse(sor[4]));
                            }
                            else
                            {
                                kolcsonTomb[i] = null;
                            }
                        }
                    }
                }
                f.Close();
                return kolcsonTomb;
            }
            else
            {
                return null;
            }
        }// Létrehozza a kölcsönzés objektumtömböt, mindig ugyanannyi elemű, mint a társasjáték tömb. Ha társasjátékhoz nem tartozik kölcsönzés, annál az indexnél az értéke null
        static void Mentes(string file, Tarsasjatek[] jatekTomb, Kolcsonzes[] kolcsonTomb)
        {
            StreamWriter f = new StreamWriter(file, false);
            for (int i = 0;i < jatekTomb.Length;i++)
            {
                if (jatekTomb[i].GetType() == typeof(PartiJatek))
                {
                    PartiJatek jatek = (PartiJatek)jatekTomb[i];
                    f.WriteLine($"0;{jatek.Nev};{jatek.Tipus};{jatek.Nepszeruseg};{jatek.JatekosSzam};{jatek.Kolcsonozve}");
                }
                else if (jatekTomb[i].GetType() == typeof(StrategiaJatek))
                {
                    StrategiaJatek jatek = (StrategiaJatek)jatekTomb[i];
                    f.WriteLine($"0;{jatek.Nev};{jatek.Tipus};{jatek.JatekosSzint};{jatek.JatekosSzam};{jatek.Kolcsonozve}");
                }
                else
                {
                    f.WriteLine($"0;{jatekTomb[i].Nev};{jatekTomb[i].Tipus};{jatekTomb[i].JatekosSzam};{jatekTomb[i].Kolcsonozve}");
                }
            }

            for (int i = 0; i < kolcsonTomb.Length; i++)
            {
                if (kolcsonTomb[i] != null)
                {
                    f.WriteLine($"1;{kolcsonTomb[i].Tarsasjatek};{kolcsonTomb[i].KolcsonzoNev};{kolcsonTomb[i].KolcsDatum};{kolcsonTomb[i].VisszaDatum}");
                }
            }

            f.Close();
        }// elmenti a tömbök adatait a fáljba
        static bool KolcsonCheck(Kolcsonzes[] tomb)
        {
            if (tomb == null)
            {
                return false;
            }
            else
            {
                for (int i = 0; i < tomb.Length; i++)
                {
                    if (tomb[i] != null)
                    {
                        return true;
                    }
                }
                return false;
            }
        }// ha legalább egy kölcsönzés létezik igazat küld vissza
        static void JatekEdit( ref Tarsasjatek jatek, Kolcsonzes kolcson)
        {
            int i = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("Melyik adatot szeretné módosítani?");
                Console.WriteLine($"1 - Név ({jatek.Nev})");
                Console.WriteLine($"2 - Típus ({jatek.Tipus})");
                Console.WriteLine($"3 - Játékosszám ({jatek.JatekosSzam})");
                if (jatek.GetType() == typeof(PartiJatek))
                {
                    PartiJatek parti = (PartiJatek)jatek;
                    Console.WriteLine($"4 - Értékelés ({parti.Nepszeruseg}/10)");
                }else if(jatek.GetType() == typeof(StrategiaJatek))
                {
                    StrategiaJatek strat = (StrategiaJatek)jatek;
                    Console.WriteLine($"4 - Játkékosszint ({strat.JatekosSzint})");
                }
                Console.WriteLine("0 - Vissza");

                i = int.Parse(Console.ReadLine());
                Console.Clear();

                switch (i)
                {
                    case 1:
                        Console.WriteLine("Adja meg az új nevet");
                        string nev = Console.ReadLine();
                        jatek.Nev = nev;
                        if (jatek.Kolcsonozve)
                        {
                            kolcson.Tarsasjatek = nev;
                        }
                        break;
                    case 2:
                        Console.WriteLine("Adja meg az új típust");
                        string tipus = Console.ReadLine();
                        if(tipus.Contains("parti") || tipus.Contains("Parti"))
                        {
                            Console.WriteLine("Adja meg a játék értékelését tizes skálán");
                            int ertekeles = int.Parse(Console.ReadLine());
                            jatek = new PartiJatek(jatek.Nev, jatek.JatekosSzam, ertekeles, jatek.Kolcsonozve);
                        }else if(tipus.Contains("Stratégia")|| tipus.Contains("stratégia") || tipus.Contains("Stratégiai") || tipus.Contains("stratégiai"))
                        {
                            Console.WriteLine("Adja meg a játékosszintet");
                            string szint = Console.ReadLine();
                            jatek = new StrategiaJatek(jatek.Nev, jatek.JatekosSzam, szint, jatek.Kolcsonozve);
                        }
                        else
                        {
                            jatek = new Tarsasjatek(jatek.Nev, tipus, jatek.JatekosSzam, jatek.Kolcsonozve);
                        }
                        break;

                    case 3:
                        Console.WriteLine("Adja meg az új játékosszámot");
                        jatek.JatekosSzam = int.Parse(Console.ReadLine());
                        break;
                    case 4:
                        if(jatek.GetType() == typeof(PartiJatek))
                        {
                            Console.WriteLine("Adja meg az új értékelést (tizes skála)");
                            PartiJatek parti = (PartiJatek)jatek;
                            parti.Nepszeruseg = int.Parse(Console.ReadLine());
                        }else if(jatek.GetType() == typeof(StrategiaJatek))
                        {
                            Console.WriteLine("Adja meg az új játékosszintet");
                            StrategiaJatek strat = (StrategiaJatek)jatek;
                            strat.JatekosSzint = Console.ReadLine();
                        }
                        break;
                }

            } while (i != 0);
        }// Játékmódosítás
        static void KolcsonEdit(Kolcsonzes kolcson)
        {
            if(kolcson != null)
            {
                int i = 0;
                do
                {
                    Console.Clear();
                    Console.WriteLine("Melyik adatot szeretné módosítani?");
                    Console.WriteLine($"1 - Kölcsönző neve ({kolcson.KolcsonzoNev})");
                    Console.WriteLine($"2 - Kölcsönzés dátuma ({kolcson.KolcsDatum})");
                    Console.WriteLine($"3 - Határidő ({kolcson.VisszaDatum})");
                    Console.WriteLine($"0 - Vissza");
                    i = int.Parse(Console.ReadLine());
                    Console.Clear();

                    switch (i)
                    {
                        case 1:
                            Console.WriteLine("Adja meg az új nevet");
                            kolcson.KolcsonzoNev = Console.ReadLine();
                            break;

                        case 2:
                            Console.WriteLine("Adja meg az új dátumot (YYYY.MM.DD)");
                            try
                            {
                                kolcson.KolcsDatum = DateTime.Parse(Console.ReadLine());
                            }
                            catch (FormatException)
                            {
                                Console.WriteLine("Sikertelen módosítás, rossz formátumban adta meg a dátumot");
                                Console.ReadLine();
                            }
                            catch (InvalidDatumException)
                            {
                                Console.WriteLine("Sikertelen módosítás, a kölcsönzés dátuma nem lehet késöbb mint a visszaviteli határidő");
                                Console.ReadLine();
                            }
                            break;

                        case 3:
                            Console.WriteLine("Adja meg az új dátumot (YYYY.MM.DD)");
                            try
                            {
                                kolcson.VisszaDatum = DateTime.Parse(Console.ReadLine());
                            }
                            catch (FormatException)
                            {
                                Console.WriteLine("Sikertelen módosítás, rossz formátumban adta meg a dátumot");
                                Console.ReadLine();
                            }
                            catch (InvalidDatumException)
                            {
                                Console.WriteLine("Sikertelen módosítás, a visszaviteli határidő nem lehet elöbb mint a kölcsönzés dátuma");
                                Console.ReadLine();
                            }
                            break;
                    }
                } while (i != 0);
            }
        }// Kölcsönmódosítás
    }
}
