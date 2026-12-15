using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        CultureInfo culture = CultureInfo.InvariantCulture;

        const int Capacity = 100;
        double[] values = new double[Capacity];
        int count = 0;

        FillFromKeyboard(values, ref count, Capacity, culture);
        Console.WriteLine($"Після заповнення у Main: count = {count}");

        RunTypeExperiment();

        bool running = true;
        while (running)
        {
            Console.WriteLine("\n=== МЕНЮ (ВАРІАНТ 14) ===");
            Console.WriteLine("1. Додати значення");
            Console.WriteLine("2. Видалити за номером");
            Console.WriteLine("3. Показати статистику");
            Console.WriteLine("4. Показати масив таблицею");
            Console.WriteLine("5. Знайти найбільше значення та його номер");
            Console.WriteLine("0. Вихід");
            Console.Write("Ваш вибір: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    if (count >= Capacity)
                    {
                        Console.WriteLine("Місця в масиві більше немає.");
                        break;
                    }
                    Console.Write("Введіть значення (double): ");
                    if (double.TryParse(Console.ReadLine(), NumberStyles.Any, culture, out double newValue))
                    {
                        AddValue(values, ref count, newValue, Capacity);
                        Console.WriteLine($"Поточний count у Main: {count}");
                    }
                    else
                    {
                        Console.WriteLine("Помилка: введено не коректне число.");
                    }
                    break;

                case "2":
                    if (count == 0)
                    {
                        Console.WriteLine("Масив порожній — видаляти нічого.");
                        break;
                    }
                    Console.Write($"Введіть номер елемента для видалення (0..{count - 1}): ");
                    if (int.TryParse(Console.ReadLine(), out int index))
                    {
                        RemoveAt(values, ref count, index);
                    }
                    else
                    {
                        Console.WriteLine("Помилка: введено не коректний номер.");
                    }
                    break;

                case "3":
                    Statistics(values, count, out double sum, out double average);
                    if (count == 0)
                    {
                        Console.WriteLine("Масив порожній. Сума = 0, середнє = 0.");
                    }
                    else
                    {
                        Console.WriteLine($"Кількість елементів: {count}");
                        Console.WriteLine($"Сума: {sum:F2}");
                        Console.WriteLine($"Середнє значення: {average:F2}");
                    }
                    break;

                case "4":
                    PrintTable(values, count);
                    break;

                case "5":
                    if (TryFindMax(values, count, out double maxValue, out int maxIndex))
                    {
                        Console.WriteLine($"Найбільше значення: {maxValue:F2}, його номер (індекс): {maxIndex}");
                    }
                    else
                    {
                        Console.WriteLine("Масив порожній — найбільшого значення немає.");
                    }
                    break;

                case "0":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Невірний пункт меню.");
                    break;
            }
        }
    }

    static void FillFromKeyboard(double[] values, ref int count, int capacity, CultureInfo culture)
    {
        Console.Write("Скільки значень хочете ввести з клавіатури? ");
        if (!int.TryParse(Console.ReadLine(), out int amount) || amount < 0)
        {
            Console.WriteLine("Некоректна кількість.");
            return;
        }

        for (int i = 0; i < amount; i++)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Досягнуто максимальну місткість масиву.");
                break;
            }

            Console.Write($"Введіть елемент [{count}]: ");
            if (double.TryParse(Console.ReadLine(), NumberStyles.Any, culture, out double number))
            {
                AddValue(values, ref count, number, capacity);
            }
            else
            {
                Console.WriteLine("Помилка введення. Повторіть цей елемент.");
                i--;
            }
        }
    }

    static void AddValue(double[] values, ref int count, double newValue, int capacity)
    {
        if (count == capacity)
        {
            Console.WriteLine("Місця більше немає.");
            return;
        }

        values[count] = newValue;
        count++;
    }

    static void Statistics(double[] values, int count, out double sum, out double average)
    {
        sum = 0;
        for (int i = 0; i < count; i++)
        {
            sum += values[i];
        }

        average = count > 0 ? sum / count : 0;
    }

    static void PrintTable(double[] values, int count)
    {
        if (count == 0)
        {
            Console.WriteLine("Масив порожній.");
            return;
        }

        Console.WriteLine("+--------+--------------+");
        Console.WriteLine("| Номер  | Значення     |");
        Console.WriteLine("+--------+--------------+");
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"| {i,-6} | {values[i],12:F2} |");
        }
        Console.WriteLine("+--------+--------------+");
    }

    static bool TryFindMax(double[] values, int count, out double maxValue, out int maxIndex)
    {
        if (count <= 0)
        {
            maxValue = 0;
            maxIndex = -1;
            return false;
        }

        maxValue = values[0];
        maxIndex = 0;

        for (int i = 1; i < count; i++)
        {
            if (values[i] > maxValue)
            {
                maxValue = values[i];
                maxIndex = i;
            }
        }

        return true;
    }

    static void RunTypeExperiment()
    {
        int x = 14;
        int[] arr = { 14, 28, 42 };

        Console.WriteLine("\n--- Дослід (значущий int без ref vs елемент масиву) ---");
        Console.WriteLine($"До виклику: x = {x}, arr[0] = {arr[0]}");

        ChangeIntWithoutRef(x);
        ChangeArrayItem(arr);

        Console.WriteLine($"Після виклику: x = {x}, arr[0] = {arr[0]}");
    }

    static void ChangeIntWithoutRef(int value)
    {
        value += 100;
    }

    static void ChangeArrayItem(int[] items)
    {
        items[0] += 100;
    }

    static void RemoveAt(double[] values, ref int count, int index)
    {
        if (index < 0 || index >= count)
        {
            Console.WriteLine("Неправильний номер елемента. Змін немає.");
            return;
        }

        for (int i = index; i < count - 1; i++)
        {
            values[i] = values[i + 1];
        }

        count--;
        values[count] = 0;
        Console.WriteLine($"Елемент №{index} видалено. Новий count = {count}.");
    }
}