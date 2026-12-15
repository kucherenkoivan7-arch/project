using System;
using System.Globalization;

class Program
{
    const int Capacity = 100;

    static int[] ids = new int[Capacity];
    static string[] titles = new string[Capacity];
    static string[] categories = new string[Capacity];
    static DateTime[] dates = new DateTime[Capacity];
    static double[] amounts = new double[Capacity];
    static int[] statusIds = new int[Capacity];
    static bool[] flags = new bool[Capacity];

    static int count = 0;
    static int nextId = 1;

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        CultureInfo culture = new CultureInfo("uk-UA");

        bool running = true;
        while (running)
        {
            Console.WriteLine("\n=== МЕНЮ ===");
            Console.WriteLine("1. Показати всі записи");
            Console.WriteLine("2. Додати запис");
            Console.WriteLine("3. Заповнити тестовими записами (6 шт.)");
            Console.WriteLine("0. Вихід");
            Console.Write("Оберіть дію: ");

            string? choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    PrintRecordsTable(culture);
                    break;
                case "2":
                    AddRecord(culture);
                    break;
                case "3":
                    SeedSampleRecords();
                    break;
                case "0":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Невідомий пункт меню.");
                    break;
            }
        }
    }

    static void AddRecord(CultureInfo culture)
    {
        if (count == Capacity)
        {
            Console.WriteLine("Сховище заповнене, видаліть щось зайве.");
            return;
        }

        string title = ReadNonEmptyText("Назва / опис: ");
        string category = ReadNonEmptyText("Категорія / тип: ");
        DateTime date = ReadDate("Дата (дд.мм.рррр): ", culture);
        double amount = ReadDouble("Числове значення / сума: ", 0, 1000000, culture);
        int statusId = ReadInt("Код статусу / довідника (1-4): ", 1, 4);
        bool flag = ReadBool("Ознака (так/ні): ");

        ids[count] = nextId;
        titles[count] = title;
        categories[count] = category;
        dates[count] = date;
        amounts[count] = amount;
        statusIds[count] = statusId;
        flags[count] = flag;

        count++;
        nextId++;

        Console.WriteLine($"Додано запис №{ids[count - 1]}.");
    }

    static void PrintRecordsTable(CultureInfo culture)
    {
        if (count == 0)
        {
            Console.WriteLine("Записів поки немає.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"{"№",4} {"Назва",-24} {"Категорія",-18} {"Дата",-12} {"Сума",10} {"Код",4} {"Ознака",7}");
        Console.WriteLine(new string('-', 83));

        for (int i = 0; i < count; i++)
        {
            string flagText = flags[i] ? "так" : "ні";
            Console.WriteLine(
                $"{ids[i],4} {titles[i],-24} {categories[i],-18} {dates[i].ToString("dd.MM.yyyy", culture),-12} {amounts[i],10:F2} {statusIds[i],4} {flagText,7}"
            );
        }

        double summary = CalculateSummary(amounts, statusIds, flags, count);
        Console.WriteLine(new string('-', 83));
        Console.WriteLine($"Записів: {count}. Підсумкова величина: {summary:F2}");
    }

    static void SeedSampleRecords()
    {
        string[] sampleTitles =
        {
            "Запис 1",
            "Запис 2",
            "Запис 3",
            "Запис 4",
            "Запис 5",
            "Запис 6"
        };
        string[] sampleCategories =
        {
            "Категорія А",
            "Категорія Б",
            "Категорія А",
            "Категорія В",
            "Категорія Б",
            "Категорія А"
        };
        DateTime[] sampleDates =
        {
            new DateTime(2026, 9, 10),
            new DateTime(2026, 9, 14),
            new DateTime(2026, 9, 18),
            new DateTime(2026, 9, 22),
            new DateTime(2026, 9, 25),
            new DateTime(2026, 9, 28)
        };
        double[] sampleAmounts = { 120.50, 240.00, 85.25, 310.00, 150.75, 95.00 };
        int[] sampleStatuses = { 1, 2, 1, 3, 2, 4 };
        bool[] sampleFlags = { true, false, true, true, false, true };

        int added = 0;
        for (int i = 0; i < sampleTitles.Length; i++)
        {
            if (count == Capacity)
            {
                Console.WriteLine("Сховище заповнене.");
                break;
            }

            ids[count] = nextId;
            titles[count] = sampleTitles[i];
            categories[count] = sampleCategories[i];
            dates[count] = sampleDates[i];
            amounts[count] = sampleAmounts[i];
            statusIds[count] = sampleStatuses[i];
            flags[count] = sampleFlags[i];

            count++;
            nextId++;
            added++;
        }

        Console.WriteLine($"Додано готових записів: {added}. Усього записів: {count}.");
    }

    static double CalculateSummary(double[] itemAmounts, int[] itemStatuses, bool[] itemFlags, int itemCount)
    {
        if (itemCount == 0)
        {
            return 0;
        }

        double total = 0;
        for (int i = 0; i < itemCount; i++)
        {
            total += itemAmounts[i];
        }

        return total;
    }

    static string ReadNonEmptyText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }
            Console.WriteLine("Поле не може бути порожнім.");
        }
    }

    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (int.TryParse(input, out int value) && value >= min && value <= max)
            {
                return value;
            }
            Console.WriteLine($"Потрібне ціле число від {min} до {max}.");
        }
    }

    static double ReadDouble(string prompt, double min, double max, CultureInfo culture)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input != null)
            {
                string normalized = input.Trim().Replace(',', '.');
                if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double value)
                    && value >= min && value <= max)
                {
                    return value;
                }
            }
            Console.WriteLine($"Потрібне число від {min} до {max}.");
        }
    }

    static DateTime ReadDate(string prompt, CultureInfo culture)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (DateTime.TryParseExact(
                input?.Trim(),
                "dd.MM.yyyy",
                culture,
                DateTimeStyles.None,
                out DateTime date))
            {
                return date;
            }
            Console.WriteLine("Введіть дату у форматі дд.мм.рррр (наприклад, 15.12.2026).");
        }
    }

    static bool ReadBool(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? answer = Console.ReadLine()?.Trim().ToLowerInvariant();
            if (answer == "так" || answer == "т" || answer == "yes" || answer == "y")
            {
                return true;
            }
            if (answer == "ні" || answer == "н" || answer == "no" || answer == "n")
            {
                return false;
            }
            Console.WriteLine("Введіть «так» або «ні».");
        }
    }
}