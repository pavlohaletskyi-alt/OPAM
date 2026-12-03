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
            Console.WriteLine("3 - Найбільше значення");
            Console.WriteLine("4 - Дослід: значення і посилання");
            Console.WriteLine("5 - Видалити за номером");
            Console.WriteLine("6 - Показати статистику");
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

                case "3":
                    FindMax(values, count, out double max, out int maxNumber);
                    if (count == 0)
                    {
                        Console.WriteLine("Масив порожній, найбільшого значення немає.");
                    }
                    else
                    {
                        Console.WriteLine($"Найбільше значення: {max}, його номер: {maxNumber}");
                    }
                    break;

                case "4":
                    int number = 50;
                    int[] prices = { 50, 70, 90 };

                    Console.WriteLine($"int до виклику: {number}");
                    ChangeNumber(number);
                    Console.WriteLine($"int після виклику: {number}");

                    Console.WriteLine($"prices[0] до виклику: {prices[0]}");
                    ChangeElement(prices);
                    Console.WriteLine($"prices[0] після виклику: {prices[0]}");
                    break;

                case "5":
                    if (count == 0)
                    {
                        Console.WriteLine("Масив порожній, видаляти нічого.");
                        break;
                    }
                    PrintTable(values, count);
                    Console.Write("Номер для видалення: ");
                    if (int.TryParse(Console.ReadLine(), out int removeNumber))
                    {
                        // користувач рахує з 1, а масив - з 0
                        RemoveAt(values, ref count, removeNumber - 1);
                    }
                    else
                    {
                        Console.WriteLine("Номер має бути цілим числом.");
                    }
                    break;

                case "6":
                    if (count == 0)
                    {
                        Console.WriteLine("Масив порожній, статистики немає.");
                        break;
                    }
                    Statistics(values, count, out double sum, out double average);
                    Console.WriteLine($"Кількість: {count}");
                    Console.WriteLine($"Сума: {sum:F2}");
                    Console.WriteLine($"Середнє: {average:F2}");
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

    // Повертає через out найбільше значення та його номер (з 1)
    static void FindMax(double[] values, int count, out double max, out int number)
    {
        // порожній набір: номер -1 означає "не знайдено"
        if (count == 0)
        {
            max = 0;
            number = -1;
            return;
        }

        max = values[0];
        number = 1;
        for (int i = 1; i < count; i++)
        {
            if (values[i] > max)
            {
                max = values[i];
                number = i + 1;
            }
        }
    }

    // int передається копією: у Main нічого не зміниться
    static void ChangeNumber(int value)
    {
        value = value + 100;
        Console.WriteLine($"  всередині ChangeNumber: {value}");
    }

    // Масив передається посиланням: елемент зміниться і в Main
    static void ChangeElement(int[] array)
    {
        array[0] = array[0] + 100;
        Console.WriteLine($"  всередині ChangeElement: {array[0]}");
    }

    // Видаляє елемент з індексом index (з 0), зсуваючи решту вліво
    static void RemoveAt(double[] values, ref int count, int index)
    {
        if (index < 0 || index >= count)
        {
            Console.WriteLine("Неправильний номер.");
            return;
        }

        for (int i = index; i < count - 1; i++)
        {
            values[i] = values[i + 1];
        }

        count--;
        values[count] = 0; // очищаємо звільнену комірку
        Console.WriteLine("Елемент видалено.");
    }

    // Повертає через out суму та середнє
    static void Statistics(double[] values, int count, out double sum, out double average)
    {
        sum = 0;
        for (int i = 0; i < count; i++)
        {
            sum += values[i];
        }

        average = count > 0 ? sum / count : 0;
    }
}
