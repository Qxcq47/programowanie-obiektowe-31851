using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace KlinikaWeterynaryjna
{
    [JsonDerivedType(typeof(Pies), typeDiscriminator: "pies")]
    [JsonDerivedType(typeof(Kot), typeDiscriminator: "kot")]
    public abstract class Pacjent
    {
        // Hermetyzacja 
        private string _imie;
        private int _wiek;
        
        public string Imie
        {
            get { return _imie; }
            set 
            { 
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Imię nie może być puste!");
                _imie = value; 
            }
        }
        public int Wiek
        {
            get { return _wiek; }
            set 
            { 
                // Walidacja 
                if (value < 0) throw new ArgumentException("Wiek nie może być ujemny!");
                _wiek = value; 
            }
        }
        
        public string Wlasciciel { get; set; }

        public Pacjent(string imie, int wiek, string wlasciciel)
        {
            Imie = imie;       
            Wiek = wiek;
            Wlasciciel = wlasciciel;
        }

        // Polimorfizm 
        public abstract string badanie();

        public override string ToString()
        {
            return "Pacjent: " + Imie + " (Wiek: " + Wiek + "), Właściciel: " + Wlasciciel;
        }
    }

    // Dziedziczenie
    public class Pies : Pacjent
    {
        public string Rasa { get; set; }

        public Pies(string imie, int wiek, string wlasciciel, string rasa) 
            : base(imie, wiek, wlasciciel)
        {
            Rasa = rasa;
        }

        // Polimorfizm
        public override string badanie()
        {
            return "Sprawdzenie szczepienia na wściekliznę i ocena stawów.";
        }

        public override string ToString()
        {
            return base.ToString() + " | Typ: PIES, Rasa: " + Rasa;
        }
    }
    public class Kot : Pacjent
    {
        public bool CzyWychodzacy { get; set; }

        public Kot(string imie, int wiek, string wlasciciel, bool czyWychodzacy) 
            : base(imie, wiek, wlasciciel)
        {
            CzyWychodzacy = czyWychodzacy;
        }

        public override string badanie()
        {
            
            string dodatkowyTest = CzyWychodzacy ? "Test na pasożyty" : "Kontrola wagi";
            return "Ocena uzębienia. " + dodatkowyTest;
        }

        public override string ToString()
        {
            string tryb = CzyWychodzacy ? "Wychodzący" : "Kanapowiec";
            return base.ToString() + " | Typ: KOT, Tryb: " + tryb;
        }
    }

    public class Rejestracja
    {
        private const string plik = "klinika_pacjenci.json";
        
        // Kolekcje generyczne
        public List<Pacjent> ListaPacjentow { get; private set; }

        public Rejestracja()
        {
            ListaPacjentow = new List<Pacjent>();
        }

        public void DodajPacjenta(Pacjent p)
        {
            ListaPacjentow.Add(p);
            Console.WriteLine("Dodano pacjenta: " + p.Imie);
        }

        public bool UsunPacjenta(int index)
        {
            if (index >= 0 && index < ListaPacjentow.Count)
            {
                Pacjent usuwany = ListaPacjentow[index];
                ListaPacjentow.RemoveAt(index);
                Console.WriteLine("Usunięto: " + usuwany.Imie);
                return true;
            }
            return false;
        }

        // Zapis JSON
        public void ZapiszStan()
        {
            var opcje = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(ListaPacjentow, opcje);
            File.WriteAllText(plik, json);
            Console.WriteLine("Zapisano dane do pliku.");
        }

        // Odczyt JSON
        public void WczytajStan()
        {
            if (!File.Exists(plik))
            {
                Console.WriteLine("Brak pliku z danymi.");
                return;
            }

            string json = File.ReadAllText(plik);
            var wczytani = JsonSerializer.Deserialize<List<Pacjent>>(json);
            
            if (wczytani != null)
            {
                ListaPacjentow = wczytani;
                Console.WriteLine("Wczytano " + ListaPacjentow.Count + " pacjentów.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Rejestracja klinika = new Rejestracja();
            bool dzialanie = true;
            
            while (dzialanie)
            {
                Console.WriteLine("\n--- KLINIKA WETERYNARYJNA ---");
                Console.WriteLine("1. Dodaj PSA");
                Console.WriteLine("2. Dodaj KOTA");
                Console.WriteLine("3. Lista pacjentów");
                Console.WriteLine("4. Usuń pacjenta");
                Console.WriteLine("5. Zapisz do pliku");
                Console.WriteLine("6. Wczytaj z pliku");
                Console.WriteLine("7. Wyjście");
                Console.Write("Wybierz opcję: ");

                string wybor = Console.ReadLine();
                
                switch (wybor)
                {
                    case "1":
                        DodajPsa(klinika);
                        break;
                    case "2":
                        DodajKota(klinika);
                        break;
                    case "3":
                        WyswietlListe(klinika.ListaPacjentow);
                        break;
                    case "4":
                        UsunPacjentaUI(klinika);
                        break;
                    case "5":
                        klinika.ZapiszStan();
                        break;
                    case "6":
                        klinika.WczytajStan();
                        break;
                    case "7":
                        dzialanie = false;
                        break;
                    default:
                        Console.WriteLine("Zły wybór.");
                        break;
                }
            }
        }

        static void UsunPacjentaUI(Rejestracja r)
        {
            if (r.ListaPacjentow.Count == 0)
            {
                Console.WriteLine("Lista jest pusta.");
                return;
            }

            Console.WriteLine("\n--- USUWANIE ---");
            for (int i = 0; i < r.ListaPacjentow.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + r.ListaPacjentow[i].Imie);
            }

            Console.Write("Podaj numer do usunięcia: ");
            if (int.TryParse(Console.ReadLine(), out int numer))
            {
                bool sukces = r.UsunPacjenta(numer - 1);
                if (!sukces) Console.WriteLine("Nie ma takiego numeru.");
            }
            else
            {
                Console.WriteLine("To nie jest liczba.");
            }
        }

        static void DodajPsa(Rejestracja r)
        {
            Console.WriteLine("Podaj imię psa: ");
            string imie = Console.ReadLine();

            Console.WriteLine("Podaj wiek: ");
            int wiek = int.Parse(Console.ReadLine());

            Console.WriteLine("Podaj właściciela: ");
            string wlasciciel = Console.ReadLine();

            Console.WriteLine("Rasa: ");
            string rasa = Console.ReadLine();
            
            Pies p = new Pies(imie, wiek, wlasciciel, rasa);
            r.DodajPacjenta(p);
        }

        static void DodajKota(Rejestracja r)
        {
            Console.WriteLine("Podaj imię kota: ");
            string imie = Console.ReadLine();

            Console.WriteLine("Podaj wiek: ");
            int wiek = int.Parse(Console.ReadLine());

            Console.WriteLine("Podaj właściciela: ");
            string wlasciciel = Console.ReadLine();

            Console.WriteLine("Czy wychodzący? (t/n): ");
            string odp = Console.ReadLine();
            bool wychodzacy = (odp == "t");

            Kot k = new Kot(imie, wiek, wlasciciel, wychodzacy);
            r.DodajPacjenta(k);
        }

        static void WyswietlListe(List<Pacjent> lista)
        {
            Console.WriteLine("\n--- LISTA ---");
            if (lista.Count == 0)
            {
                Console.WriteLine("Pusto.");
                return;
            }

            foreach (var p in lista)
            {
                Console.WriteLine("-----------------------------");
                Console.WriteLine(p.ToString()); 
                Console.WriteLine("Zalecenie: " + p.badanie()); 
            }
        }
    }
}