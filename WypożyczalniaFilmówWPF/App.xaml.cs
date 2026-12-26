using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace WypożyczalniaFilmówWPF
{
    /// <summary>
    /// Logika interakcji dla klasy App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // bin\Debug -> dwa foldery wyżej jest folder projektu
            string folderProjektu = System.IO.Path.GetFullPath(
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\.."));

            if (System.IO.File.Exists(System.IO.Path.Combine(folderProjektu, "Wypozyczalnia.db")))
                AppDomain.CurrentDomain.SetData("DataDirectory", folderProjektu);

            base.OnStartup(e);
        }

    }
}
