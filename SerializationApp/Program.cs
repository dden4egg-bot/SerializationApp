using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace SerializationApp
{
    // ============================================================
    // Завдання 1 – Дроби (Fraction)
    // ============================================================
    public class Fraction
    {
        public int Numerator { get; set; }
        public int Denominator { get; set; }

        public Fraction() { } // для десеріалізації

        public Fraction(int numerator, int denominator)
        {
            Numerator = numerator;
            Denominator = denominator;
        }

        public override string ToString() => $"{Numerator}/{Denominator}";
    }

    // ============================================================
    // Завдання 2, 3, 4 – Журнали та статті
    // ============================================================
    public class Article
    {
        public string Title { get; set; }
        public int SymbolCount { get; set; }
        public string Announce { get; set; }

        public override string ToString() => $"{Title} ({SymbolCount} символів)";
    }

    public class Magazine
    {
        public string Title { get; set; }
        public string Publisher { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int PageCount { get; set; }

        // Завдання 3 – список статей
        public List<Article> Articles { get; set; } = new List<Article>();

        public override string ToString()
        {
            return $"{Title} | {Publisher} | {ReleaseDate:dd.MM.yyyy} | {PageCount} стор. | Статей: {Articles.Count}";
        }
    }

    // ============================================================
    // Головна програма
    // ============================================================
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Модуль 13. Серіалізація (Newtonsoft.Json) ===");
                Console.WriteLine("1. Завдання 1 – Дроби");
                Console.WriteLine("2. Завдання 2 – Журнал");
                Console.WriteLine("3. Завдання 3 – Журнал + Статті");
                Console.WriteLine("4. Завдання 4 – Масив журналів");
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": Task1_Fractions(); break;
                    case "2": Task2_Magazine(); break;
                    case "3": Task3_MagazineWithArticles(); break;
                    case "4": Task4_MagazineArray(); break;
                    case "0": return;
                    default: Console.WriteLine("Невірний вибір."); break;
                }
                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey();
            }
        }

        // ------------------------------------------------------------
        // Завдання 1 – Дроби (JSON)
        // ------------------------------------------------------------
        static void Task1_Fractions()
        {
            Console.WriteLine("\n=== Завдання 1. Дроби ===");
            Console.Write("Скільки дробів ви хочете ввести? ");
            if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
            {
                Console.WriteLine("Невірна кількість.");
                return;
            }

            Fraction[] fractions = new Fraction[count];
            for (int i = 0; i < count; i++)
            {
                Console.Write($"Дріб {i + 1} (чисельник/знаменник, наприклад 3/4): ");
                string input = Console.ReadLine();
                string[] parts = input.Split('/');
                if (parts.Length == 2 &&
                    int.TryParse(parts[0], out int num) &&
                    int.TryParse(parts[1], out int den) && den != 0)
                {
                    fractions[i] = new Fraction(num, den);
                }
                else
                {
                    Console.WriteLine("Невірний формат, спробуйте ще.");
                    i--;
                }
            }

            Console.WriteLine("\nВведені дроби:");
            foreach (var f in fractions) Console.WriteLine(f);

            // Серіалізація в JSON
            string json = JsonConvert.SerializeObject(fractions, Formatting.Indented);
            File.WriteAllText("fractions.json", json);
            Console.WriteLine($"\nJSON збережено у файл 'fractions.json'");
            Console.WriteLine(json);

            // Десеріалізація
            string loadedJson = File.ReadAllText("fractions.json");
            Fraction[] loadedFractions = JsonConvert.DeserializeObject<Fraction[]>(loadedJson);
            Console.WriteLine("\nДесеріалізовані дроби:");
            foreach (var f in loadedFractions) Console.WriteLine(f);
        }

        // ------------------------------------------------------------
        // Завдання 2 – Журнал (JSON)
        // ------------------------------------------------------------
        static void Task2_Magazine()
        {
            Console.WriteLine("\n=== Завдання 2. Журнал ===");
            Magazine mag = new Magazine();

            Console.Write("Назва журналу: ");
            mag.Title = Console.ReadLine();
            Console.Write("Назва видавництва: ");
            mag.Publisher = Console.ReadLine();
            Console.Write("Дата випуску (дд.мм.рррр): ");
            if (!DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime date))
            {
                Console.WriteLine("Невірний формат дати.");
                return;
            }
            mag.ReleaseDate = date;
            Console.Write("Кількість сторінок: ");
            if (!int.TryParse(Console.ReadLine(), out int pages) || pages <= 0)
            {
                Console.WriteLine("Невірне значення.");
                return;
            }
            mag.PageCount = pages;

            Console.WriteLine("\nВведений журнал:");
            Console.WriteLine(mag);

            // Серіалізація в JSON
            string json = JsonConvert.SerializeObject(mag, Formatting.Indented);
            File.WriteAllText("magazine.json", json);
            Console.WriteLine($"\nJSON збережено у файл 'magazine.json'");
            Console.WriteLine(json);

            // Десеріалізація
            string loadedJson = File.ReadAllText("magazine.json");
            Magazine loadedMag = JsonConvert.DeserializeObject<Magazine>(loadedJson);
            Console.WriteLine("\nДесеріалізований журнал:");
            Console.WriteLine(loadedMag);
        }

        // ------------------------------------------------------------
        // Завдання 3 – Журнал + Статті (JSON)
        // ------------------------------------------------------------
        static void Task3_MagazineWithArticles()
        {
            Console.WriteLine("\n=== Завдання 3. Журнал + Статті ===");
            Magazine mag = new Magazine();

            Console.Write("Назва журналу: ");
            mag.Title = Console.ReadLine();
            Console.Write("Назва видавництва: ");
            mag.Publisher = Console.ReadLine();
            Console.Write("Дата випуску (дд.мм.рррр): ");
            if (!DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime date))
            {
                Console.WriteLine("Невірний формат дати.");
                return;
            }
            mag.ReleaseDate = date;
            Console.Write("Кількість сторінок: ");
            if (!int.TryParse(Console.ReadLine(), out int pages) || pages <= 0)
            {
                Console.WriteLine("Невірне значення.");
                return;
            }
            mag.PageCount = pages;

            Console.Write("Скільки статей додати? ");
            if (!int.TryParse(Console.ReadLine(), out int articleCount) || articleCount < 0)
            {
                Console.WriteLine("Невірна кількість.");
                return;
            }

            for (int i = 0; i < articleCount; i++)
            {
                Console.WriteLine($"\nСтаття {i + 1}:");
                Article article = new Article();
                Console.Write("  Назва: ");
                article.Title = Console.ReadLine();
                Console.Write("  Кількість символів: ");
                if (!int.TryParse(Console.ReadLine(), out int symbols) || symbols <= 0)
                {
                    Console.WriteLine("  Невірне значення, пропускаємо статтю.");
                    continue;
                }
                article.SymbolCount = symbols;
                Console.Write("  Анонс: ");
                article.Announce = Console.ReadLine();
                mag.Articles.Add(article);
            }

            Console.WriteLine("\nВведений журнал:");
            Console.WriteLine(mag);
            foreach (var a in mag.Articles)
                Console.WriteLine($"  - {a}");

            // Серіалізація в JSON
            string json = JsonConvert.SerializeObject(mag, Formatting.Indented);
            File.WriteAllText("magazine_with_articles.json", json);
            Console.WriteLine($"\nJSON збережено у файл 'magazine_with_articles.json'");
            Console.WriteLine(json);

            // Десеріалізація
            string loadedJson = File.ReadAllText("magazine_with_articles.json");
            Magazine loadedMag = JsonConvert.DeserializeObject<Magazine>(loadedJson);
            Console.WriteLine("\nДесеріалізований журнал:");
            Console.WriteLine(loadedMag);
            foreach (var a in loadedMag.Articles)
                Console.WriteLine($"  - {a}");
        }

        // ------------------------------------------------------------
        // Завдання 4 – Масив журналів (JSON)
        // ------------------------------------------------------------
        static void Task4_MagazineArray()
        {
            Console.WriteLine("\n=== Завдання 4. Масив журналів ===");
            Console.Write("Скільки журналів ви хочете ввести? ");
            if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
            {
                Console.WriteLine("Невірна кількість.");
                return;
            }

            Magazine[] magazines = new Magazine[count];
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\n--- Журнал {i + 1} ---");
                Magazine mag = new Magazine();

                Console.Write("  Назва журналу: ");
                mag.Title = Console.ReadLine();
                Console.Write("  Назва видавництва: ");
                mag.Publisher = Console.ReadLine();
                Console.Write("  Дата випуску (дд.мм.рррр): ");
                if (!DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime date))
                {
                    Console.WriteLine("  Невірний формат дати, пропускаємо.");
                    i--;
                    continue;
                }
                mag.ReleaseDate = date;
                Console.Write("  Кількість сторінок: ");
                if (!int.TryParse(Console.ReadLine(), out int pages) || pages <= 0)
                {
                    Console.WriteLine("  Невірне значення, пропускаємо.");
                    i--;
                    continue;
                }
                mag.PageCount = pages;

                // Додаємо кілька статей для демонстрації
                mag.Articles.Add(new Article { Title = "Стаття 1", SymbolCount = 1200, Announce = "Анонс статті 1" });
                mag.Articles.Add(new Article { Title = "Стаття 2", SymbolCount = 800, Announce = "Анонс статті 2" });

                magazines[i] = mag;
            }

            Console.WriteLine("\nВведені журнали:");
            foreach (var m in magazines)
            {
                Console.WriteLine(m);
                foreach (var a in m.Articles)
                    Console.WriteLine($"  - {a}");
            }

            // Серіалізація масиву в JSON
            string json = JsonConvert.SerializeObject(magazines, Formatting.Indented);
            File.WriteAllText("magazines_array.json", json);
            Console.WriteLine($"\nJSON збережено у файл 'magazines_array.json'");
            Console.WriteLine(json);

            // Десеріалізація
            string loadedJson = File.ReadAllText("magazines_array.json");
            Magazine[] loadedMagazines = JsonConvert.DeserializeObject<Magazine[]>(loadedJson);
            Console.WriteLine("\nДесеріалізовані журнали:");
            foreach (var m in loadedMagazines)
            {
                Console.WriteLine(m);
                foreach (var a in m.Articles)
                    Console.WriteLine($"  - {a}");
            }
        }
    }
}