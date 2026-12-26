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
            FilmyCol.Add(new Film { Nazwa = "Kill Bill", Autor = "Quentin Tarantino", Rok = 2003 });

            Filmy.ItemsSource = FilmyCol;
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
            FilmyCol.Add(nowyFilm);
            Tytuł.Clear();
            Autor.Clear();
            Rok.Clear();
        }
    }
}
