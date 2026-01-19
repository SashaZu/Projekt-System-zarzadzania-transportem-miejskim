using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text; 


public abstract class Pojazd
{
    public int Id { get; set; }
    public string Marka { get; set; }
    public string Rejestracja { get; set; }

    public Pojazd() { }

    public Pojazd(int id, string marka, string rejestracja)
    {
        Id = id;
        Marka = marka;
        Rejestracja = rejestracja;
    }
}

public class Autobus : Pojazd
{
    public int IloscMiejsc { get; set; }
    public bool CzyPrzegubowy { get; set; }

    public Autobus() { }

    public Autobus(int id, string marka, string rejestracja, int iloscMiejsc, bool przegubowy)
        : base(id, marka, rejestracja)
    {
        IloscMiejsc = iloscMiejsc;
        CzyPrzegubowy = przegubowy;
    }

    public override string ToString()
    {
        string typPojazdu = CzyPrzegubowy ? "Przegubowy (Długi)" : "Standardowy (Krótki)";
        return $"[ID: {Id}] {Marka} ({Rejestracja}) | Miejsc: {IloscMiejsc} | Typ: {typPojazdu}";
    }
}


public class ManagerZajezdni
{
    private List<Autobus> _listaAutobusow = new List<Autobus>();
    private const string SciezkaDoPliku = "baza_danych.json";

    public ManagerZajezdni()
    {
        WczytajZPliku();
    }

    public void DodajAutobus(Autobus autobus)
    {
        if (_listaAutobusow.Any(x => x.Id == autobus.Id))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("BŁĄD: Autobus o takim ID już istnieje!");
            Console.ResetColor();
            return;
        }

        _listaAutobusow.Add(autobus);
        ZapiszDoPliku();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Sukces! Dodano nowy autobus.");
        Console.ResetColor();
    }

    public void WyswietlWszystkie()
    {
        Console.WriteLine("\n=== LISTA POJAZDÓW W ZAJEZDNI ===");
        if (_listaAutobusow.Count == 0)
        {
            Console.WriteLine("(Baza jest pusta)");
        }
        else
        {
            foreach (var bus in _listaAutobusow)
            {
                Console.WriteLine(bus.ToString());
            }
        }
    }

    public void EdytujRejestracje(int id, string nowaRejestracja)
    {
        var bus = _listaAutobusow.FirstOrDefault(x => x.Id == id);
        if (bus != null)
        {
            bus.Rejestracja = nowaRejestracja;
            ZapiszDoPliku();
            Console.WriteLine("Zaktualizowano numer rejestracyjny.");
        }
        else
        {
            Console.WriteLine("Nie znaleziono pojazdu o podanym ID.");
        }
    }

    public void UsunPojazd(int id)
    {
        var bus = _listaAutobusow.FirstOrDefault(x => x.Id == id);
        if (bus != null)
        {
            _listaAutobusow.Remove(bus);
            ZapiszDoPliku();
            Console.WriteLine("Usunięto pojazd z bazy.");
        }
        else
        {
            Console.WriteLine("Nie znaleziono pojazdu.");
        }
    }

    private void ZapiszDoPliku()
    {
        try
        {
            var opcje = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(_listaAutobusow, opcje);
            File.WriteAllText(SciezkaDoPliku, jsonString);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Wystąpił problem z zapisem: {ex.Message}");
        }
    }

    private void WczytajZPliku()
    {
        if (!File.Exists(SciezkaDoPliku)) return;

        try
        {
            string jsonString = File.ReadAllText(SciezkaDoPliku);
            _listaAutobusow = JsonSerializer.Deserialize<List<Autobus>>(jsonString);
        }
        catch (Exception)
        {
            Console.WriteLine("Plik z danymi jest uszkodzony lub pusty.");
        }
    }
}


class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8; 
        ManagerZajezdni manager = new ManagerZajezdni();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- SYSTEM ZARZĄDZANIA TRANSPORTEM ---");
            Console.WriteLine("1. Wyświetl wszystkie autobusy");
            Console.WriteLine("2. Dodaj nowy autobus");
            Console.WriteLine("3. Edytuj rejestrację autobusu");
            Console.WriteLine("4. Usuń autobus");
            Console.WriteLine("0. Wyjście");
            Console.WriteLine("-----------------------------------------");
            Console.Write("Twój wybór: ");

            string wybor = Console.ReadLine();

            try
            {
                switch (wybor)
                {
                    case "1":
                        manager.WyswietlWszystkie();
                        NacisnijEnter();
                        break;

                    case "2":
                        Console.WriteLine("\n--- DODAWANIE NOWEGO AUTOBUSU ---");

                        int id;
                        while (true)
                        {
                            Console.Write("Podaj ID (np. 101): ");
                            if (int.TryParse(Console.ReadLine(), out id))
                            {
                                break; 
                            }
                            WyswietlBlad("To nie jest poprawna liczba! Spróbuj ponownie.");
                        }

                        string marka;
                        while (true)
                        {
                            Console.Write("Podaj Markę (np. Solaris): ");
                            marka = Console.ReadLine().Trim();
                            if (!string.IsNullOrEmpty(marka))
                            {
                                break;
                            }
                            WyswietlBlad("Marka nie może być pusta!");
                        }

                        string rej;
                        while (true)
                        {
                            Console.Write("Podaj Rejestrację (np. RZ 12345): ");
                            rej = Console.ReadLine().Trim();
                            if (!string.IsNullOrEmpty(rej))
                            {
                                break;
                            }
                            WyswietlBlad("Rejestracja nie może być pusta!");
                        }

                        int miejsca;
                        while (true)
                        {
                            Console.Write("Ilość miejsc (liczba): ");
                            if (int.TryParse(Console.ReadLine(), out miejsca) && miejsca > 0)
                            {
                                break;
                            }
                            WyswietlBlad("Wpisz poprawną liczbę miejsc (większą od 0)!");
                        }

                        bool czyPrzegubowy = false;
                        while (true)
                        {
                            Console.Write("Czy jest autobus przegubowy? (tak/nie): ");
                            string odp = Console.ReadLine().Trim().ToLower();

                            if (odp == "tak")
                            {
                                czyPrzegubowy = true;
                                break;
                            }
                            else if (odp == "nie")
                            {
                                czyPrzegubowy = false;
                                break;
                            }
                            else
                            {
                                WyswietlBlad("Niepoprawna odpowiedź! Wpisz 'tak' lub 'nie'.");
                            }
                        }

                        Autobus nowyBus = new Autobus(id, marka, rej, miejsca, czyPrzegubowy);
                        manager.DodajAutobus(nowyBus);
                        NacisnijEnter();
                        break;

                    case "3":
                        int idEdit;
                        while (true)
                        {
                            Console.Write("\nPodaj ID autobusu do edycji: ");
                            if (int.TryParse(Console.ReadLine(), out idEdit)) break;
                            WyswietlBlad("To musi być liczba!");
                        }

                        string nowaRej;
                        while (true)
                        {
                            Console.Write("Wpisz nową rejestrację: ");
                            nowaRej = Console.ReadLine().Trim();
                            if (!string.IsNullOrEmpty(nowaRej)) break;
                            WyswietlBlad("Rejestracja nie może być pusta!");
                        }

                        manager.EdytujRejestracje(idEdit, nowaRej);
                        NacisnijEnter();
                        break;

                    case "4":
                        int idDel;
                        while (true)
                        {
                            Console.Write("\nPodaj ID autobusu do usunięcia: ");
                            if (int.TryParse(Console.ReadLine(), out idDel)) break;
                            WyswietlBlad("To musi być liczba!");
                        }

                        manager.UsunPojazd(idDel);
                        NacisnijEnter();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Nie ma takiej opcji.");
                        NacisnijEnter();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nWYSTĄPIŁ KRYTYCZNY BŁĄD: {ex.Message}");
                NacisnijEnter();
            }
        }
    }

    static void WyswietlBlad(string komunikat)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"BŁĄD: {komunikat}");
        Console.ResetColor();
    }

    static void NacisnijEnter()
    {
        Console.WriteLine("\n[Naciśnij ENTER aby wrócić do menu]");
        Console.ReadLine();
    }
}