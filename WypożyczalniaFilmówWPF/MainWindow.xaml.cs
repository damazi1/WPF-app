using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WypożyczalniaFilmówWPF
{
    /// <summary>
    /// Logika interakcji dla klasy MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<Film> FilmyCol { get; set; } = new ObservableCollection<Film>();
        public MainWindow()
        {
            InitializeComponent();
            Filmy.ItemsSource = FilmyCol;
            WczytajFilmy();
        }

        private void WczytajFilmy()
        {
            FilmyCol.Clear();
            using (var db = new WypożyczalniaContext())
            {
                foreach (var film in db.Filmy.ToList())
                    FilmyCol.Add(film);
            }
        }
        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            return;
        }

        private void BtnDodaj_Click(object sender, RoutedEventArgs e)
        {
            if(!int.TryParse(Rok.Text, out int rok))
            {
                MessageBox.Show("Podaj poprawny rok.");
                return;
            }
            Film nowyFilm = new Film(Tytuł.Text, Autor.Text, rok);
            using (var db = new WypożyczalniaContext())
            {
                db.Filmy.Add(nowyFilm);
                db.SaveChanges();
            }
            FilmyCol.Add(nowyFilm);
            Tytuł.Clear();
            Autor.Clear();
            Rok.Clear();
        }

        private void BtnUsun_Click(object sender, RoutedEventArgs e)
        {
            if (!(Filmy.SelectedItem is Film zaznaczony))
            {
                MessageBox.Show("Zaznacz film na liście.");
                return;
            }
            using (var db = new WypożyczalniaContext())
            {
                var film = db.Filmy.Find(zaznaczony.Id);
                if (film != null)
                {
                    if (film.KlientId != null)
                    {
                        MessageBox.Show("Film jest wypożyczony, najpierw należy go zwrócić.");
                        return;
                    }
                    db.Filmy.Remove(film);
                    db.SaveChanges();
                }
            }
            FilmyCol.Remove(zaznaczony);
        }
        private void BtnSzcegóły_Click(object sender, RoutedEventArgs e)
        {
            return;
        }

        private void BtnEdytuj_Click(object sender, RoutedEventArgs e)
        {
            return;
        }
        private void BtnWypożycz_Click(object sender, RoutedEventArgs e)
        {
            return;
        }

        private void BtnOddaj_Click(object sender, RoutedEventArgs e)
        {
            return;
        }
    }
}
