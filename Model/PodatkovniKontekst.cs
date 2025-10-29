using System;
using System.Collections.Generic;
using System.IO;

namespace Knjiznica.Model
{
    public class PodatkovniKontekst
    {
        private List<Ucenik> _ucenici;
        private List<Knjiga> _knjige;
        private List<Posudba> _posudbe;
        public List<Ucenik> Ucenici { get { return this._ucenici; } }
        public List<Knjiga> Knjige { get { return this._knjige; } }
        public List<Posudba> Posudbe { get { return this._posudbe; } }

        public PodatkovniKontekst()
        {
            // Kod instanciranja kontek. objekta čitamo pod. iz datoteka
            this._ucenici = UcitajUcenike();
            this._knjige = UcitajKnjige();
            this._posudbe = UcitajPosudbe();
        }

        public void DodajUcenika(Ucenik ucenik)
        {

            this.Ucenici.Add(ucenik);
            SpremiUcenike();

        }

        public void BrisiUcenika(Ucenik ucenik)
        {

            this.Ucenici.Remove(ucenik);
            SpremiUcenike();

        }


        private string datUcenici = "kurtoni.txt.txt";
        private string datKnjige = "knjige.txt";
        private string datPosudbe = "posudbe.dat";

        // Učitavanje podataka
        private List<Ucenik> UcitajUcenike()
        {
            List<Ucenik> ucenici = new List<Ucenik>();

            if (File.Exists(datUcenici))
            {
                using (StreamReader sr = new StreamReader(datUcenici))
                {
                    while (!sr.EndOfStream)
                    {
                        string linija = sr.ReadLine();

                        // Splitamo liniju i definiramo objekt učenik
                        string[] polja = linija.Split('|');

                        Ucenik u = new Ucenik();
                        u.OIB = polja[0];
                        u.Ime = polja[1];
                        u.Prezime = polja[2];
                        u.Adresa = polja[3];
                        u.Telefon = polja[4];
                        u.Razred = int.Parse(polja[5]);

                        // Dodajemo pročitanog učenika u listu
                        ucenici.Add(u);
                    }
                }
            }

            return ucenici;
        }

        private List<Knjiga> UcitajKnjige()
        {
            List<Knjiga> knjige = new List<Knjiga>();

            if (File.Exists(datKnjige))
            {
                using (StreamReader sr = new StreamReader(datKnjige))
                {
                    while (!sr.EndOfStream)
                    {
                        string linija = sr.ReadLine();

                        // Splitamo liniju i definiramo objekt knjigu
                        string[] polja = linija.Split('|');

                        Knjiga k = new Knjiga();
                        k.ISBN = polja[0];
                        k.Autor = polja[1];
                        k.Naslov = polja[2];
                        k.GodinaIzdanja = int.Parse(polja[3]);
                        k.BrojPrimjeraka = int.Parse(polja[4]);

                        // Dodajemo pročitanu knjigu :-) u listu
                        knjige.Add(k);
                    }
                }
            }

            return knjige;
        }

        private List<Posudba> UcitajPosudbe()
        {
            List<Posudba> posudbe = new List<Posudba>();

            if (File.Exists(datPosudbe))
            {
                using (StreamReader sr = new StreamReader(datPosudbe))
                {
                    while (!sr.EndOfStream)
                    {
                        string linija = sr.ReadLine();

                        // Splitamo liniju i definiramo objekt posudbu
                        string[] polja = linija.Split('|');

                        Posudba p = new Posudba();

                        // Posudbe definiramo koristeći odgovarajuće objekte u već definiranim kolekcijama Ucenici, odnosno Knjige
                        p.Ucenik = this.Ucenici.Find(
                          delegate (Ucenik u)
                          {
                              return u.OIB == polja[0];
                          });
                        p.Knjiga = Knjige.Find(
                          delegate (Knjiga k)
                          {
                              return k.ISBN == polja[1];
                          });

                        p.DatumPosudbe = DateTime.Parse(polja[2]);
                        p.BrojDana = int.Parse(polja[3]);

                        // Dodajemo posudbu u listu
                        posudbe.Add(p);
                    }
                }
            }

            return posudbe;
        }

        // Svaki zapis spremamo kao redak s poljima odvojenim znakom |
        public void SpremiUcenike()
        {
            using (StreamWriter sw = new StreamWriter(datUcenici))
            {
                foreach (Ucenik u in this.Ucenici)
                {
                    sw.WriteLine("{0}|{1}|{2}|{3}|{4}|{5}",
                      u.OIB, u.Ime, u.Prezime,
                      u.Adresa, u.Telefon, u.Razred);
                }
            }
        }

        public void SpremiKnjige()
        {
            using (StreamWriter sw = new StreamWriter(datKnjige))
            {
                foreach (Knjiga k in this.Knjige)
                {
                    sw.WriteLine("{0}|{1}|{2}|{3}|{4}",
                      k.ISBN, k.Autor, k.Naslov,
                      k.GodinaIzdanja, k.BrojPrimjeraka);
                }
            }
        }

        public void SpremiPosudbe()
        {
            using (StreamWriter sw = new StreamWriter(datPosudbe))
            {
                foreach (Posudba p in this.Posudbe)
                {
                    sw.WriteLine("{0}|{1}|{2}|{3}",
                      p.Ucenik.OIB, p.Knjiga.ISBN,
                      p.DatumPosudbe.ToShortDateString(), p.BrojDana);
                }
            }
        }
    }
}
