using System;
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
                Console.WriteLine("=== Інтернет-магазин ===");
                Console.WriteLine("1 — довідка про програму");
                Console.WriteLine("2 — таблиця цін залежно від знижки");
                Console.WriteLine("3 — вартість замовлення: знижка і кількість");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");

                string choice = (Console.ReadLine() ?? "").Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;
                    case "2":
                        ShowDiscountTable();
                        Pause();
                        break;
                    case "3":
                        ShowOrderTable();
                        Pause();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("До побачення.");
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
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

        static void ShowDiscountTable()
        {
            const decimal From = 0m;
            const decimal To = 40m;
            const decimal Step = 2.5m;

            Console.WriteLine($"Ціна товару {BasePrice:F2} грн залежно від знижки");
            Console.WriteLine();
            Console.WriteLine($"{"Знижка, %",10}{"Ціна, грн",14}{"Економія, грн",16}");
            Console.WriteLine(new string('-', 40));

            for (decimal discount = From; discount <= To; discount += Step)
            {
                decimal price = BasePrice * (100m - discount) / 100m;
                decimal saving = BasePrice - price;
                Console.WriteLine($"{discount,10:F1}{price,14:F2}{saving,16:F2}");
            }
        }

        static bool ReadPositiveInt(string prompt, int max, out int value)
        {
            Console.Write(prompt);
            bool ok = int.TryParse(Console.ReadLine(), out value);
            if (!ok || value <= 0 || value > max)
            {
                Console.WriteLine($"Помилка: потрібне ціле число від 1 до {max}. Таблицю не побудовано.");
                return false;
            }
            return true;
        }

        static void ShowOrderTable()
        {
            if (!ReadPositiveInt($"Кількість рядків — знижок по 5 % (1-{MaxRows}): ", MaxRows, out int rows))
            {
                return;
            }
            if (!ReadPositiveInt($"Кількість стовпців — штук товару (1-{MaxColumns}): ", MaxColumns, out int columns))
            {
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"Вартість замовлення, грн (ціна одиниці {BasePrice:F2} грн)");
            Console.WriteLine();

            Console.Write($"{"Знижка",10}");
            for (int col = 1; col <= columns; col++)
            {
                Console.Write($"{col + " шт",10}");
            }
            Console.WriteLine($"{"Разом",12}");
            Console.WriteLine(new string('-', 10 + columns * 10 + 12));

            decimal[] columnTotals = new decimal[columns];
            decimal grandTotal = 0m;

            for (int row = 1; row <= rows; row++)
            {
                int discount = row * 5;
                decimal rowTotal = 0m;

                Console.Write($"{discount + " %",10}");

                for (int col = 1; col <= columns; col++)
                {
                    decimal cost = BasePrice * col * (100 - discount) / 100m;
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
