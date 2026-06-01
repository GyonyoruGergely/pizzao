using System;
using System.Collections.Generic;
using System.Linq;

namespace pizzazo
{
    internal class Program
    {
        static Adatbazis db = new Adatbazis();
        static Belepesek userek = new Belepesek();

        static void Main(string[] args)
        {
            userek.Feltoltes();
            db.KezdetiFeltoltes();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("..Kiss Akos dögevő pizzéria..");
                Console.WriteLine(".............................");
                Console.WriteLine("  Admin bejelentkezes  : 0");
                Console.WriteLine("  Felhasznalo          : 1");
                Console.WriteLine("  Kilepes              : 2");
                Console.WriteLine(".............................");
                Console.Write("Valasztas: ");

                string valaszottaction = Console.ReadLine();

                if (valaszottaction == "2") break;

                if (valaszottaction == "0")
                {
                    if (Bejelentkezes(userek.Adminok, "Admin"))
                        AdminMenu();
                    else
                        HibasBelepes();
                }
                else if (valaszottaction == "1")
                {
                    if (Bejelentkezes(userek.Felhasznalok, "Felhasznaloi"))
                        FelhasznaloMenu();
                    else
                        HibasBelepes();
                }
                else
                {
                    Console.WriteLine("Ervenytelen valasztas!");
                    Var();
                }
            }

         
        }

        static bool Bejelentkezes(List<Felhasznalo> bejelentkezesek, string felulet)
        {
            Console.Clear();
            Console.WriteLine($"--- {felulet} bejelentkezes ---");
            Console.Write("Felhasznalonev: ");
            string felhasznalonev = Console.ReadLine();
            Console.Write("Jelszo: ");
            string jelszo = Console.ReadLine();
            return bejelentkezesek.Any(f => f.Felhasznalonev == felhasznalonev && f.Jelszo == jelszo);
        }

        static void HibasBelepes()
        {
            Console.WriteLine("Hibas felhasznalonev vagy jelszo!");
            Var();
        }

        static void AdminMenu()
        {
            string valasztottaction = "";
            while (valasztottaction != "0")
            {
                Console.Clear();
                Console.WriteLine("         ADMIN MENU          ");
                Console.WriteLine(".............................");
                Console.WriteLine("  Raktar megtekintese : 1");
                Console.WriteLine("  Menu megtekintese   : 2");
                Console.WriteLine("  Rendeles leadasa    : 3");
                Console.WriteLine("  Kilepes             : 0");
                Console.WriteLine(".............................");
                Console.Write("Valasztas: ");

                valasztottaction = Console.ReadLine();

                switch (valasztottaction)
                {
                    case "1":
                        Raktar();
                        break;
                    case "2":
                        Menu(); 
                        break;
                    case "3": 
                        Rendeles(); 
                        break;
                    case "0":
                        break;
                    default:
                        Console.WriteLine("Ervenytelen opció!");
                        Var();
                        break;
                }
            }
        }

        static void Raktar()
        {
            Console.Clear();
            Console.WriteLine("         RAKTAR              ");
            Console.WriteLine(".............................");

            for (int i = 0; i < db.Raktar.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {db.Raktar[i].Nev,-15} {db.Raktar[i].Keszlet} db");
            }

            Console.WriteLine("  Feltoltes : 1");
            Console.WriteLine("  Vissza    : 0");
            Console.Write("Valasztas: ");

            if (Console.ReadLine() != "1") return;

            Console.WriteLine("Melyik alapanyagot szeretned feltolteni? (sorszam)");
            for (int i = 0; i < db.Raktar.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {db.Raktar[i].Nev}");
            }
            Console.Write("Sorszam: ");
            int sorszam = int.Parse(Console.ReadLine());

            if (sorszam < 1 || sorszam > db.Raktar.Count)
            {
                Console.WriteLine("Hibas sorszam!");
                Var();
                return;
            }

            Console.Write("Mennyivel tolted fel? ");
            int mennyi = int.Parse(Console.ReadLine());

            if (mennyi <= 0)
            {
                Console.WriteLine("Hibas mennyiseg!");
                Var();
                return;
            }

            db.Raktar[sorszam - 1].Keszlet += mennyi;

            Console.WriteLine($"Sikeres feltoltes! {db.Raktar[sorszam - 1].Nev}: {db.Raktar[sorszam - 1].Keszlet} db");
            Var();
        }
        static void FelhasznaloMenu()
        {
            string valasztas = "";
            while (valasztas != "0")
            {
                Console.Clear();
                Console.WriteLine("      FELHASZNALOI MENU      ");
                Console.WriteLine(".............................");
                Console.WriteLine("  Menu megtekintese : 1");
                Console.WriteLine("  Rendeles leadasa  : 2");
                Console.WriteLine("  Kilepes           : 0");
                Console.WriteLine(".............................");
                Console.Write("Valasztas: ");

                valasztas = Console.ReadLine();

                switch (valasztas)
                {
                    case "1": Menu(); break;
                    case "2": Rendeles(); break;
                    case "0": break;
                    default:
                        Console.WriteLine("Ervenytelen opció!");
                        Var();
                        break;
                }
            }
        }
        static void Menu()
        {
            Console.Clear();
            Console.WriteLine("       ELERHETO PIZZAK       ");
            Console.WriteLine(".............................");

            foreach (var pizza in db.Pizzak)
            {
                Console.WriteLine($" {pizza.Nev}");
              
            }

            
            Var();
        }

        static void Rendeles()
        {   Console.Clear();
            Console.WriteLine("         RENDELES            ");
            Console.WriteLine(".............................");

            for (int i = 0; i < db.Pizzak.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {db.Pizzak[i].Nev}");
            }

            Console.Write("Valassz sorszamot: ");
            int sorszam = int.Parse(Console.ReadLine());

            if (sorszam < 1 || sorszam > db.Pizzak.Count)
            {
                Console.WriteLine("Hibas sorszam!");
                Var();
                return;
            }

            Pizza valasztott = db.Pizzak[sorszam - 1];

            Console.Write($"Hany darab {valasztott.Nev} pizzat szeretnel? ");
            int darab = int.Parse(Console.ReadLine());

            if (darab <= 0)
            {
                Console.WriteLine("Hibas darabszam!");
                Var();
                return;
            }

            bool elegendo = true;
            foreach (var elem in valasztott.Recept)
            {
                Alapanyag raktarElem = null;
                for (int i = 0; i < db.Raktar.Count; i++)
                {
                    if (db.Raktar[i].Nev == elem.Key)
                    {
                        raktarElem = db.Raktar[i];
                        break;
                    }
                }

                int szukseges = elem.Value * darab;
                int raktaron = 0;
                if (raktarElem != null)
                {
                    raktaron = raktarElem.Keszlet;
                }

                if (raktarElem == null || raktaron < szukseges)
                {
                    elegendo = false;
                    Console.WriteLine($"  Nincs eleg {elem.Key}! (szukseges: {szukseges}, raktaron: {raktaron})");
                }
            }

            if (elegendo)
            {
                foreach (var elem in valasztott.Recept)
                {
                    var raktarElem = db.Raktar.First(r => r.Nev == elem.Key);
                    raktarElem.Keszlet -= elem.Value * darab;
                }
                
                Console.WriteLine($"Sikeres rendeles! {darab}x {valasztott.Nev} elkeszult. Jó étvágyat!");
            }
            else
            {
                Console.WriteLine("Rendeles sikertelen: nincs eleg alapanyag.");
            }

            Var();
        }

        static void Var()
        {
            Console.WriteLine("Nyomj Entert a folytatáshoz");
            Console.ReadLine();
        }
    }
}