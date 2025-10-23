using System;

class Osoba
{
    public string Ime { get; set; }
    public string Prezime { get; set; }
    public int Kontakt { get; set; }
    public string Adresa { get; set; }

    public Osoba(string ime, string prezime, int kontakt, string adresa)
    {
        Ime = ime;
        Prezime = prezime;
        Kontakt = kontakt;
        Adresa = adresa;
    }
}

class Proizvod
{
    public string Naziv { get; set; }
    public string Kategorija { get; set; }
    public string RokTrajanja { get; set; }
    public double Cijena { get; set; }
    public int Kolicina { get; set; }

    public Proizvod(string naziv, string kategorija, string rokTrajanja, double cijena, int kolicina)
    {
        Naziv = naziv;
        Kategorija = kategorija;
        RokTrajanja = rokTrajanja;
        Cijena = cijena;
        Kolicina = kolicina;
    }
}

class Dobavljac : Osoba
{
    public string Tvrtka { get; set; }
    public string OIB { get; set; }
    public Proizvod[] Proizvodi { get; set; }
    public int BrojProizvoda { get; set; }

    public Dobavljac(string ime, string prezime, int kontakt, string adresa, string tvrtka, string oib, int maxProizvoda)
        : base(ime, prezime, kontakt, adresa)
    {
        Tvrtka = tvrtka;
        OIB = oib;
        Proizvodi = new Proizvod[maxProizvoda];
        BrojProizvoda = 0;
    }

    public void DodajProizvod(Proizvod p)
    {
        if (BrojProizvoda < Proizvodi.Length)
        {
            Proizvodi[BrojProizvoda] = p;
            BrojProizvoda++;
        }
    }
}

class Skladiste
{
    public Dobavljac[] Dobavljaci;
    public int BrojDobavljaca;

    public Skladiste(int maxDobavljaca)
    {
        Dobavljaci = new Dobavljac[maxDobavljaca];
        BrojDobavljaca = 0;
    }

    public void DodajDobavljaca(Dobavljac d)
    {
        if (BrojDobavljaca < Dobavljaci.Length)
        {
            Dobavljaci[BrojDobavljaca] = d;
            BrojDobavljaca++;
        }
    }

    public void IspisiSve()
    {
        for (int i = 0; i < BrojDobavljaca; i++)
        {
            Console.WriteLine($"Dobavljac: {Dobavljaci[i].Ime} {Dobavljaci[i].Prezime}, Tvrtka: {Dobavljaci[i].Tvrtka}, OIB: {Dobavljaci[i].OIB}");
            Console.WriteLine("Proizvodi:");
            for (int j = 0; j < Dobavljaci[i].BrojProizvoda; j++)
            {
                var p = Dobavljaci[i].Proizvodi[j];
                Console.WriteLine($" - {p.Naziv}, Kategorija: {p.Kategorija}, Rok trajanja: {p.RokTrajanja}, Cijena: {p.Cijena}, Kolicina: {p.Kolicina}");
            }
            Console.WriteLine();
        }
    }
}

class Program
{
    static void Main()
    {
        Skladiste skladiste = new Skladiste(10);
        Dobavljac d1 = new Dobavljac("Ivan", "Ivic", 123456789, "Ulica 1", "Tvrtka1", "12345678901", 5);
        d1.DodajProizvod(new Proizvod("Mlijeko", "Prehrana", "2024-12-31", 6.5, 100));
        d1.DodajProizvod(new Proizvod("Kruh", "Prehrana", "2024-05-15", 3.0, 50));
        skladiste.DodajDobavljaca(d1);
        Dobavljac d2 = new Dobavljac("Ana", "Anic", 987654321, "Ulica 2", "Tvrtka2", "10987654321", 5);
        d2.DodajProizvod(new Proizvod("Sok", "Pice", "2025-01-20", 4.0, 200));
        skladiste.DodajDobavljaca(d2);
        skladiste.IspisiSve();
    }
}