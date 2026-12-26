using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WypożyczalniaFilmówWPF
{
    public class Klient
    {
        public int Id { get; set; }
        public string Imie { get; set; }
        public string Nazwisko { get; set; }
        public string Adres { get; set; }
        public ICollection<Film> Filmy { get; set; } = new List<Film>();
        public Klient() { }
        public Klient(string imie, string nazwisko, string adres)
        {
            Imie=imie;
            Nazwisko=nazwisko;
            Adres=adres;
        }
    }
}
