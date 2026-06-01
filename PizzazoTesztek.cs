namespace pizzazo.Tests.Unit
{
    public class PizzazoTesztek
    {
        Adatbazis db;
        Belepesek userek;

        [Fact]
        public void Bejelentkezes_HelyesAdatok_SikeresBejelentkezes()
        {
            db = new Adatbazis();
            db.KezdetiFeltoltes();
            userek = new Belepesek();
            userek.Feltoltes();
            
            bool eredmeny = false;
           
            for (int i = 0; i < userek.Felhasznalok.Count; i++)
            {
                if (userek.Felhasznalok[i].Felhasznalonev == "user" && userek.Felhasznalok[i].Jelszo == "user1234")
                {
                    eredmeny = true;
                }
            }
            
            Assert.True(eredmeny);
        }

        [Fact]
        public void Bejelentkezes_HibásJelszo_SikertelenBejelentkezes()
        {
            db = new Adatbazis();
            db.KezdetiFeltoltes();
            userek = new Belepesek();
            userek.Feltoltes();
           
            bool eredmeny = false;
            
            for (int i = 0; i < userek.Felhasznalok.Count; i++)
            {
                if (userek.Felhasznalok[i].Felhasznalonev == "user" && userek.Felhasznalok[i].Jelszo == "rosszjelszo")
                {
                    eredmeny = true;
                }
            }
            
            Assert.False(eredmeny);
        }

        [Fact]
        public void Rendeles_ElegendoAlapanyag_KeszletCsokkent()
        {
            db = new Adatbazis();
            db.KezdetiFeltoltes();
            userek = new Belepesek();
            userek.Feltoltes();
           
            Pizza margherita = db.Pizzak[0];
            int sajtElotte = db.Raktar[1].Keszlet;
 
            foreach (var elem in margherita.Recept)
            {
                for (int i = 0; i < db.Raktar.Count; i++)
                {
                    if (db.Raktar[i].Nev == elem.Key)
                    {
                        db.Raktar[i].Keszlet -= elem.Value * 2;
                    }
                }
            }
            
            Assert.Equal(sajtElotte - 4, db.Raktar[1].Keszlet);
        }

        [Fact]
        public void Rendeles_NincsElegAlapanyag_RendelesElutasitva()
        {
            db = new Adatbazis();
            db.KezdetiFeltoltes();
            userek = new Belepesek();
            userek.Feltoltes();
            
            Pizza margherita = db.Pizzak[0];
            bool elegendo = true;

            
            foreach (var elem in margherita.Recept)
            {
                for (int i = 0; i < db.Raktar.Count; i++)
                {
                    if (db.Raktar[i].Nev == elem.Key && db.Raktar[i].Keszlet < elem.Value * 20)
                    {
                        elegendo = false;
                    }
                }
            }
           
            Assert.False(elegendo);
        }

        [Fact]
        public void RaktarFeltoltes_UtanaRendelesSikeres()
        {
            db = new Adatbazis();
            db.KezdetiFeltoltes();
            userek = new Belepesek();
            userek.Feltoltes();

           
            db.Raktar[1].Keszlet += 20;
            Pizza margherita = db.Pizzak[0];
            bool elegendo = true;


            foreach (var elem in margherita.Recept)
            {
                for (int i = 0; i < db.Raktar.Count; i++)
                {
                    if (db.Raktar[i].Nev == elem.Key && db.Raktar[i].Keszlet < elem.Value * 20)
                    { 
                        elegendo = false;
                    }
                }
            }
            Assert.True(elegendo);
        }
    }
}
