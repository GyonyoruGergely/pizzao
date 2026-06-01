using System;
using System.Collections.Generic;

namespace pizzazo
{
    public class Felhasznalo
    {
        public string Felhasznalonev { get; set; }
        public string Jelszo { get; set; }
    }

    public class Alapanyag
    {
        public string Nev { get; set; } 
        public int Keszlet { get; set; }
    }

    public class Pizza
    {
        public string Nev { get; set; } 
        public Dictionary<string, int> Recept { get; set; } = new Dictionary<string, int>();
    }

    public class Belepesek
    {
        public List<Felhasznalo> Felhasznalok = new List<Felhasznalo>();
        public List<Felhasznalo> Adminok = new List<Felhasznalo>();

        public void Feltoltes()
        {
            Felhasznalok.Add(new Felhasznalo { Felhasznalonev = "user", Jelszo = "user1234" });
            Adminok.Add(new Felhasznalo { Felhasznalonev = "admin", Jelszo = "admin123" });
            Adminok.Add(new Felhasznalo { Felhasznalonev = "foadmin", Jelszo = "admin123" });
        }
    }

    public class Adatbazis
    {
        public List<Alapanyag> Raktar = new List<Alapanyag>();
        public List<Pizza> Pizzak = new List<Pizza>();

        public void KezdetiFeltoltes()
        {
            Pizzak.Add(new Pizza
            {
                Nev = "Margherita",
                Recept = new Dictionary<string, int>
                {
                    { "Teszta", 1 }, { "PizzaSzosz", 1 }, { "Sajt", 2 }
                }
            });
            Pizzak.Add(new Pizza
            {
                Nev = "Pizza al Prosciutto",
                Recept = new Dictionary<string, int>
                {
                    { "Teszta", 1 }, { "PizzaSzosz", 1 }, { "Sajt", 1 }, { "Sonka", 2 }
                }
            });
            Pizzak.Add(new Pizza
            {
                Nev = "Songoku",
                Recept = new Dictionary<string, int>
                {
                    { "Teszta", 1 }, { "PizzaSzosz", 1 }, { "Sajt", 1 },
                    { "Sonka", 1 }, { "Gomba", 1 }, { "Kukorica", 1 }
                }
            });
            Pizzak.Add(new Pizza
            {
                Nev = "Diavola",
                Recept = new Dictionary<string, int>
                {
                    { "Teszta", 1 }, { "PizzaSzosz", 1 }, { "Sajt", 1 }, { "Szalami", 2 }
                }
            });

            Raktar.Add(new Alapanyag { Nev = "Teszta", Keszlet = 20 });
            Raktar.Add(new Alapanyag { Nev = "Sajt", Keszlet = 20 });
            Raktar.Add(new Alapanyag { Nev = "Sonka", Keszlet = 20 });
            Raktar.Add(new Alapanyag { Nev = "Kukorica", Keszlet = 20 });
            Raktar.Add(new Alapanyag { Nev = "Gomba", Keszlet = 20 });
            Raktar.Add(new Alapanyag { Nev = "PizzaSzosz", Keszlet = 20 });
            Raktar.Add(new Alapanyag { Nev = "Szalami", Keszlet = 20 });
        }
    }
}