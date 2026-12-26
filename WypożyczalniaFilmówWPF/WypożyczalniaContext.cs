using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace WypożyczalniaFilmówWPF
{
    public class WypożyczalniaContext : DbContext
    {
        public WypożyczalniaContext() : base("name=WypozyczalniaDb") { }

        public DbSet<Film> Filmy { get; set; }
        public DbSet<Klient> Klienci { get; set; }
    }
}
