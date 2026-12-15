using System;
using System.Globalization;
using System.Text;

namespace OnlineShop
{
    internal class Program
    {
        const decimal BasePrice = 1000m;
        const int MaxRows = 20;
        const int MaxColumns = 10;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            bool running = true;
            while (running)
            {
                ShowMenu();
                string choice = ReadMenuChoice();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": ShowDiscountTable(); Pause(); break;
                    case "3": ShowOrderTable(); Pause(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Немає такого пункту. Спробуйте ще раз."); Pause(); break;
                }
            }

            Console.WriteLine("До побачення.");
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Інтернет-магазин ===");
            Console.WriteLine("1 — довідка про програму");
            Console.WriteLine("2 — таблиця цін залежно від знижки");
            Console.WriteLine("3 — вартість замовлення: знижка і кількість");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        static string ReadMenuChoice()
        {
            return (Console.ReadLine() ?? "").Trim();
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static void ShowAbout()
        {
            Console.WriteLine("Тема проєкту: Інтернет-магазин.");
            Console.WriteLine("Головна сутність: товар.");
            Console.WriteLine("Поля запису (8):");
            Console.WriteLine($"  {"артикул",-22} int");
            Console.WriteLine($"  {"назва",-22} string");
            Console.WriteLine($"  {"категорія",-22} string");
            Console.WriteLine($"  {"ціна",-22} decimal");
            Console.WriteLine($"  {"знижка у відсотках",-22} int");
            Console.WriteLine($"  {"залишок",-22} int");
            Console.WriteLine($"  {"рейтинг",-22} double");
            Console.WriteLine($"  {"чи є в наявності",-22} bool");
            Console.WriteLine("Підсумкова величина: кількість товарів зі знижкою та сумарна вартість складу.");
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? "").Trim().Replace(',', '.');

                bool ok = double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value);
                if (!ok)
                {
                    Console.WriteLine("Помилка: потрібне число. Спробуйте ще раз.");
                }
                else if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}. Спробуйте ще раз.");
                }
                else
                {
                    return value;
                }
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                bool ok = int.TryParse(Console.ReadLine(), out int value);
                if (!ok)
                {
                    Console.WriteLine("Помилка: потрібне ціле число. Спробуйте ще раз.");
                }
                else if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}. Спробуйте ще раз.");
                }
                else
                {
                    return value;
                }
            }
        }

        static decimal CalculateDiscountedPrice(decimal price, double discountPercent)
        {
            return price * (decimal)(100.0 - discountPercent) / 100m;
        }

        static decimal CalculateOrderCost(decimal unitPrice, int quantity, int discountPercent)
        {
            return unitPrice * quantity * (100 - discountPercent) / 100m;
        }

        static void ShowDiscountTable()
        {
            double from = ReadDouble("Початкова знижка, % (0-100): ", 0, 100);
            double to = ReadDouble($"Кінцева знижка, % ({from}-100): ", from, 100);
            double step = ReadDouble("Крок, % (0,5-50): ", 0.5, 50);

            Console.WriteLine();
            PrintDiscountTable(from, to, step);
        }

        static void PrintDiscountTable(double from, double to, double step)
        {
            Console.WriteLine($"Ціна товару {BasePrice:F2} грн залежно від знижки");
            Console.WriteLine();
            Console.WriteLine($"{"Знижка, %",10}{"Ціна, грн",14}{"Економія, грн",16}");
            Console.WriteLine(new string('-', 40));

            for (double discount = from; discount <= to + 1e-9; discount += step)
            {
                decimal price = CalculateDiscountedPrice(BasePrice, discount);
                decimal saving = BasePrice - price;
                Console.WriteLine($"{discount,10:F1}{price,14:F2}{saving,16:F2}");
            }
        }

        static void ShowOrderTable()
        {
            int rows = ReadInt($"Кількість рядків — знижок по 5 % (1-{MaxRows}): ", 1, MaxRows);
            int columns = ReadInt($"Кількість стовпців — штук товару (1-{MaxColumns}): ", 1, MaxColumns);

            Console.WriteLine();
            PrintOrderTable(rows, columns);
        }

        static void PrintOrderTableHeader(int columns)
        {
            Console.Write($"{"Знижка",10}");
            for (int col = 1; col <= columns; col++)
            {
                Console.Write($"{col + " шт",10}");
            }
            Console.WriteLine($"{"Разом",12}");
            Console.WriteLine(new string('-', 10 + columns * 10 + 12));
        }

        static void PrintOrderTable(int rows, int columns)
        {
            Console.WriteLine($"Вартість замовлення, грн (ціна одиниці {BasePrice:F2} грн)");
            Console.WriteLine();
            PrintOrderTableHeader(columns);

            decimal[] columnTotals = new decimal[columns];
            decimal grandTotal = 0m;

            for (int row = 1; row <= rows; row++)
            {
                int discount = row * 5;
                decimal rowTotal = 0m;

                Console.Write($"{discount + " %",10}");

                for (int col = 1; col <= columns; col++)
                {
                    decimal cost = CalculateOrderCost(BasePrice, col, discount);
                    Console.Write($"{cost,10:F2}");
                    rowTotal += cost;
                    columnTotals[col - 1] += cost;
                }

                Console.WriteLine($"{rowTotal,12:F2}");
                grandTotal += rowTotal;
            }

            Console.WriteLine(new string('-', 10 + columns * 10 + 12));
            Console.Write($"{"Разом",10}");
            for (int col = 0; col < columns; col++)
            {
                Console.Write($"{columnTotals[col],10:F2}");
            }
            Console.WriteLine($"{grandTotal,12:F2}");
        }
    }
}
