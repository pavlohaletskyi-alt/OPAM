using System;
using System.Globalization;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        // Масив і лічильник живуть тільки в Main
        const int Capacity = 100;
        double[] values = new double[Capacity];
        int count = 0;

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("===== МЕНЮ =====");
            Console.WriteLine("1 - Додати значення");
            Console.WriteLine("2 - Показати таблицю");
            Console.WriteLine("0 - Вийти");
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine();

            if (choice == null || choice == "0")
            {
                break;
            }

            switch (choice)
            {
                case "1":
                    Console.Write("Введіть число: ");
                    string text = (Console.ReadLine() ?? "").Replace(',', '.');
                    if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double newValue)
                        && !double.IsNaN(newValue) && !double.IsInfinity(newValue))
                    {
                        AddValue(values, ref count, newValue, Capacity);
                        Console.WriteLine($"Лічильник у Main: {count}");
                    }
                    else
                    {
                        Console.WriteLine("Це не число.");
                    }
                    break;

                case "2":
                    PrintTable(values, count);
                    break;

                default:
                    Console.WriteLine("Немає такого пункту меню.");
                    break;
            }
        }
    }

    // Додає значення в масив. count передано через ref, щоб зміна була видна в Main
    static void AddValue(double[] values, ref int count, double newValue, int capacity)
    {
        if (count == capacity)
        {
            Console.WriteLine("Місця більше немає.");
            return;
        }

        values[count] = newValue;
        count++;
        Console.WriteLine("Значення додано.");
    }

    // Виводить заповнену частину масиву таблицею
    static void PrintTable(double[] values, int count)
    {
        if (count == 0)
        {
            Console.WriteLine("Масив порожній.");
            return;
        }

        Console.WriteLine("  № |   Значення");
        Console.WriteLine("----+-----------");
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"{i + 1,3} | {values[i],10}");
        }
    }
}
