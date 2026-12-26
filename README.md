# WPF - APP

Wypożyczalnia filmów: aplikacja okienkowa WPF z relacyjną bazą danych SQLite (Entity Framework 6, Code First).

## Wymagania

- Windows
- Visual Studio 2022 w wersji 17.14 lub nowszej (starsze wersje mogą nie otworzyć pliku `.slnx`) z pakietem roboczym **Programowanie aplikacji klasycznych dla platformy .NET**
- .NET Framework 4.7.2 (Developer Pack)

Serwera bazy danych nie trzeba instalować. SQLite jest częścią aplikacji.

## Uruchomienie

1. Sklonuj repozytorium:

   ```powershell
   git clone https://github.com/damazi1/WPF-app.git
   ```

2. Otwórz w Visual Studio plik `WypożyczalniaFilmówWPF/WypożyczalniaFilmówWPF.slnx`.
3. Skompiluj projekt (`Ctrl+Shift+B`). Visual Studio pobierze przy tym pakiety NuGet.
4. Uruchom aplikację (`F5`).

## Baza danych

Baza tworzy się sama przy pierwszym uruchomieniu, w pliku `Wypozyczalnia.db` obok pliku `.exe` (np. `bin/Debug`). Nazwę i położenie pliku ustawia `WypozyczalniaDb` w `App.config`.

Tabele:

- `Films`: filmy
- `Klients`: klienci

Kolumna `Films.KlientId` to klucz obcy do `Klients.Id`. Klient może mieć wiele wypożyczonych filmów, a film najwyżej jednego klienta. Pusta wartość oznacza, że film jest dostępny.

## Zmiany w bazie

Projekt nie używa migracji. Po zmianie klas modelu (np. `Film`) zamknij aplikację, usuń plik `Wypozyczalnia.db` i uruchom ją ponownie, a baza utworzy się od nowa. **Zapisane w niej dane zostaną usunięte.**
