using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WypożyczalniaFilmówWPF
{
    public class Film
    {
        public int Id { get; set; }
        public string Nazwa { get; set; }
        public string Autor { get; set; }
        public int Rok { get; set; }
        public int? KlientId { get; set; }
        public Klient Klient { get; set; }
        public Film() { }
        public Film (string nazwa, string autor, int rok)
        {
            Nazwa = nazwa;
            Autor = autor;
            Rok = rok;
        }

    }
}
