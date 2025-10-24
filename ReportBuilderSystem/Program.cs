using System;
using System.Collections.Generic;

namespace ReportBuilderSystem
{
   
    public class Report
    {
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public DateTime Date { get; set; }
        public string Header { get; set; } = "";
        public string Footer { get; set; } = "";
        public List<string> Sections { get; set; } = new List<string>();
        public List<string> Tables { get; set; } = new List<string>();
        public bool IncludeTableOfContents { get; set; }

        public void DisplayReport()
        {
            Console.WriteLine("╔══════════════════════════════════════════════╗");
            Console.WriteLine("║                RAPORT SPECYFIKACJA          ║");
            Console.WriteLine("╠══════════════════════════════════════════════╣");
            Console.WriteLine($"║ Tytuł: {Title,-35} ║");
            Console.WriteLine($"║ Autor: {Author,-34} ║");
            Console.WriteLine($"║ Data: {Date.ToShortDateString(),-33} ║");
            Console.WriteLine($"║ Nagłówek: {Header,-29} ║");
            Console.WriteLine($"║ Stopka: {Footer,-30} ║");
            Console.WriteLine($"║ Spis treści: {(IncludeTableOfContents ? "Tak" : "Nie"),-25} ║");
            Console.WriteLine("╠══════════════════════════════════════════════╣");
            Console.WriteLine($"║ Sekcje: {string.Join(" | ", Sections),-29} ║");
            Console.WriteLine($"║ Tabele: {string.Join(" | ", Tables),-29} ║");
            Console.WriteLine("╚══════════════════════════════════════════════╝");
            Console.WriteLine();
        }

        public void GeneratePDF()
        {
            Console.WriteLine($"Generowanie PDF raportu: '{Title}'...");
            Console.WriteLine("Raport został pomyślnie wygenerowany!");
            Console.WriteLine();
        }
    }

 
    public interface IReportBuilder
    {
        void BuildTitle();
        void BuildAuthor();
        void BuildHeader();
        void BuildSections();
        void BuildTables();
        void BuildFooter();
        void BuildTableOfContents();
        Report GetReport();
    }

    public class FinancialReportBuilder : IReportBuilder
    {
        private Report _report = new Report();

        public void BuildTitle()
        {
            _report.Title = "Raport Finansowy Q4 2024";
        }

        public void BuildAuthor()
        {
            _report.Author = "Dział Finansów";
            _report.Date = DateTime.Now;
        }

        public void BuildHeader()
        {
            _report.Header = "FIRMA XYZ SP. Z O.O. - DANE FINANSOWE";
        }

        public void BuildSections()
        {
            _report.Sections.AddRange(new[] {
                "Wprowadzenie",
                "Analiza Przychodów",
                "Koszty Operacyjne",
                "Wynik Finansowy",
                "Wnioski"
            });
        }

        public void BuildTables()
        {
            _report.Tables.AddRange(new[] {
                "Tabela 1: Przychody kwartalne",
                "Tabela 2: Struktura kosztów",
                "Tabela 3: Wskaźniki rentowności"
            });
        }

        public void BuildFooter()
        {
            _report.Footer = "Dokument poufny - tylko do użytku wewnętrznego";
        }

        public void BuildTableOfContents()
        {
            _report.IncludeTableOfContents = true;
        }

        public Report GetReport()
        {
            return _report;
        }
    }

    public class AcademicReportBuilder : IReportBuilder
    {
        private Report _report = new Report();

        public void BuildTitle()
        {
            _report.Title = "Badania nad Sztuczną Inteligencją - 2024";
        }

        public void BuildAuthor()
        {
            _report.Author = "Dr Jan Kowalski, Uniwersytet Warszawski";
            _report.Date = DateTime.Now;
        }

        public void BuildHeader()
        {
            _report.Header = "WYDZIAŁ INFORMATYKI - PRACA BADAWCZA";
        }

        public void BuildSections()
        {
            _report.Sections.AddRange(new[] {
                "Streszczenie",
                "Wprowadzenie teoretyczne",
                "Metodologia badań",
                "Wyniki eksperymentów",
                "Dyskusja",
                "Podsumowanie",
                "Bibliografia"
            });
        }

        public void BuildTables()
        {
            _report.Tables.AddRange(new[] {
                "Tabela 1: Porównanie algorytmów",
                "Tabela 2: Wyniki testów",
                "Tabela 3: Statystyki porównawcze"
            });
        }

        public void BuildFooter()
        {
            _report.Footer = "© 2024 Uniwersytet Warszawski - Wszelkie prawa zastrzeżone";
        }

        public void BuildTableOfContents()
        {
            _report.IncludeTableOfContents = true;
        }

        public Report GetReport()
        {
            return _report;
        }
    }

    public class TechnicalReportBuilder : IReportBuilder
    {
        private Report _report = new Report();

        public void BuildTitle()
        {
            _report.Title = "Dokumentacja Systemu Informatycznego";
        }

        public void BuildAuthor()
        {
            _report.Author = "Zespół Projektowy IT";
            _report.Date = DateTime.Now;
        }

        public void BuildHeader()
        {
            _report.Header = "PROJEKT SYSTEMU ZARZĄDZANIA - v2.0";
        }

        public void BuildSections()
        {
            _report.Sections.AddRange(new[] {
                "Architektura systemu",
                "Wymagania funkcjonalne",
                "Baza danych",
                "Interfejs użytkownika",
                "Testy i wdrożenie"
            });
        }

        public void BuildTables()
        {
            _report.Tables.AddRange(new[] {
                "Tabela 1: Specyfikacja sprzętowa",
                "Tabela 2: Struktura bazy danych"
            });
        }

        public void BuildFooter()
        {
            _report.Footer = "Dokumentacja techniczna - wersja 1.0";
        }

        public void BuildTableOfContents()
        {
            _report.IncludeTableOfContents = false;
        }

        public Report GetReport()
        {
            return _report;
        }
    }

    public class CustomReportBuilder : IReportBuilder
    {
        private Report _report = new Report();

        public void BuildTitle()
        {
            Console.Write("Podaj tytuł raportu: ");
            _report.Title = Console.ReadLine() ?? "Raport Bez Tytułu";
        }

        public void BuildAuthor()
        {
            Console.Write("Podaj autora raportu: ");
            _report.Author = Console.ReadLine() ?? "Anonimowy Autor";
            _report.Date = DateTime.Now;
        }

        public void BuildHeader()
        {
            Console.Write("Podaj tekst nagłówka: ");
            _report.Header = Console.ReadLine() ?? "Standardowy Nagłówek";
        }

        public void BuildSections()
        {
            Console.WriteLine("\nDodawanie sekcji (wpisz 'koniec' aby zakończyć):");
            int sectionCount = 1;
            while (true)
            {
                Console.Write($"Sekcja {sectionCount}: ");
                string section = Console.ReadLine()?.Trim() ?? "";

                if (section.ToLower() == "koniec")
                    break;

                if (!string.IsNullOrEmpty(section))
                {
                    _report.Sections.Add(section);
                    sectionCount++;
                }
            }
        }

        public void BuildTables()
        {
            Console.WriteLine("\nDodawanie tabel (wpisz 'koniec' aby zakończyć):");
            int tableCount = 1;
            while (true)
            {
                Console.Write($"Tabela {tableCount}: ");
                string table = Console.ReadLine()?.Trim() ?? "";

                if (table.ToLower() == "koniec")
                    break;

                if (!string.IsNullOrEmpty(table))
                {
                    _report.Tables.Add(table);
                    tableCount++;
                }
            }
        }

        public void BuildFooter()
        {
            Console.Write("Podaj tekst stopki: ");
            _report.Footer = Console.ReadLine() ?? "Standardowa Stopka";
        }

        public void BuildTableOfContents()
        {
            Console.Write("Czy dodać spis treści? (t/n): ");
            string choice = Console.ReadLine()?.ToLower() ?? "n";
            _report.IncludeTableOfContents = choice == "t";
        }

        public Report GetReport()
        {
            return _report;
        }
    }

    public class ReportDirector
    {
        private IReportBuilder _builder;

        public void SetBuilder(IReportBuilder builder)
        {
            _builder = builder;
        }

        public void ConstructReport()
        {
            _builder.BuildTitle();
            _builder.BuildAuthor();
            _builder.BuildHeader();
            _builder.BuildSections();
            _builder.BuildTables();
            _builder.BuildFooter();
            _builder.BuildTableOfContents();
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            ReportDirector director = new ReportDirector();

            Console.WriteLine("📊 SYSTEM BUDOWANIA RAPORTÓW 📊");
            Console.WriteLine("================================\n");

            while (true)
            {
                Console.WriteLine("Wybierz typ raportu:");
                Console.WriteLine("1 - Raport Finansowy");
                Console.WriteLine("2 - Raport Naukowy");
                Console.WriteLine("3 - Raport Techniczny");
                Console.WriteLine("4 - Własny Raport");
                Console.WriteLine("5 - Wyjście");
                Console.Write("Twój wybór: ");

                string choice = Console.ReadLine();
                Report report = null;

                switch (choice)
                {
                    case "1":
                        var financialBuilder = new FinancialReportBuilder();
                        director.SetBuilder(financialBuilder);
                        director.ConstructReport();
                        report = financialBuilder.GetReport();
                        break;

                    case "2":
                        var academicBuilder = new AcademicReportBuilder();
                        director.SetBuilder(academicBuilder);
                        director.ConstructReport();
                        report = academicBuilder.GetReport();
                        break;

                    case "3":
                        var technicalBuilder = new TechnicalReportBuilder();
                        director.SetBuilder(technicalBuilder);
                        director.ConstructReport();
                        report = technicalBuilder.GetReport();
                        break;

                    case "4":
                        var customBuilder = new CustomReportBuilder();
                        director.SetBuilder(customBuilder);
                        director.ConstructReport();
                        report = customBuilder.GetReport();
                        break;

                    case "5":
                        Console.WriteLine("Do widzenia!");
                        return;

                    default:
                        Console.WriteLine("Nieprawidłowy wybór, spróbuj ponownie.");
                        continue;
                }

                if (report != null)
                {
                    Console.WriteLine("\n" + new string('=', 55));
                    Console.WriteLine("KONFIGURACJA RAPORTU ZAKOŃCZONA");
                    report.DisplayReport();
                    report.GeneratePDF();

                    Console.WriteLine("Naciśnij dowolny klawisz, aby kontynuować...");
                    Console.ReadKey();
                    Console.Clear();

                    Console.WriteLine("📊 SYSTEM BUDOWANIA RAPORTÓW 📊");
                    Console.WriteLine("================================\n");
                }
            }
        }
    }
}