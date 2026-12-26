using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using SQLite.CodeFirst;

namespace WypożyczalniaFilmówWPF
{
    public class WypożyczalniaContext : DbContext
    {
        public WypożyczalniaContext() : base("name=WypozyczalniaDb") { }

        public DbSet<Film> Filmy { get; set; }
        public DbSet<Klient> Klienci { get; set; }

        // Tworzy plik bazy i tabele przy pierwszym użyciu, jeśli baza jeszcze nie istnieje
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            Database.SetInitializer(new SqliteCreateDatabaseIfNotExists<WypożyczalniaContext>(modelBuilder));
        }
    }
}
