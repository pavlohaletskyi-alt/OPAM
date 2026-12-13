using System;
using System.Globalization;
using System.Text;

namespace Lab8
{
    class Program
    {
        // Константи для таблиці вартості
        const double PizzaPrice = 180;     // грн за одну піцу
        const double DeliveryPrice = 50;   // грн за доставку
        const double DayCapacity = 30;     // скільки піц кухар може приготувати за день

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": RunCostCalculator(); Pause(); break;
                    case "3": RunCostTable(); Pause(); break;
                    case "4": ShowWorkloadTable(); Pause(); break;
                    case "0": running = false; break;
                    default: ShowUnknownChoice(); Pause(); break;
                }
            }
        }

        // ---------- Меню та службові методи ----------

        static void ShowMenu()
        {
            Console.WriteLine("=== Піцерія ===");
            Console.WriteLine("1 — про програму");
            Console.WriteLine("2 — розрахунок вартості замовлення");
            Console.WriteLine("3 — таблиця вартості замовлення");
            Console.WriteLine("4 — завантаження кухарів за тиждень");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        static void Pause()
        {
            Console.WriteLine();
            Console.Write("Натисніть Enter, щоб продовжити...");
            Console.ReadLine();
            Console.Clear();
        }

        static void ShowUnknownChoice()
        {
            Console.WriteLine("Немає такого пункту.");
        }

        static void ShowAbout()
        {
            Console.WriteLine("Тема: Піцерія");
            Console.WriteLine("Сутність: Замовлення");
            Console.WriteLine("Поля:");
            Console.WriteLine("  Id            — int");
            Console.WriteLine("  Customer      — string");
            Console.WriteLine("  Pizza         — string");
            Console.WriteLine("  Quantity      — int");
            Console.WriteLine("  Price         — double");
            Console.WriteLine("  DeliveryPrice — double");
            Console.WriteLine("  IsDelivered   — bool");
        }

        // ---------- Введення з перевіркою ----------

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Console.ReadLine();
                if (text == null)
                {
                    text = "";
                }
                text = text.Trim().Replace(',', '.');

                bool ok = double.TryParse(text, NumberStyles.Float,
                    CultureInfo.InvariantCulture, out double value);

                if (!ok || double.IsNaN(value) || double.IsInfinity(value))
                {
                    Console.WriteLine("Це не число. Спробуйте ще раз.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Число має бути від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Console.ReadLine();
                if (text == null)
                {
                    text = "";
                }

                bool ok = int.TryParse(text.Trim(), out int value);

                if (!ok)
                {
                    Console.WriteLine("Це не ціле число. Спробуйте ще раз.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Число має бути від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }

        // ---------- Обчислення (нічого не виводять) ----------

        static double CalculateCost(int quantity, double price, double delivery)
        {
            return quantity * price + delivery;
        }

        static double CalculateLoadPercent(double pizzas, double capacity)
        {
            if (capacity <= 0)
            {
                return 0;
            }
            return pizzas / capacity * 100;
        }

        static double SumRow(double[,] data, int row)
        {
            double sum = 0;
            for (int col = 0; col < data.GetLength(1); col++)
            {
                sum += data[row, col];
            }
            return sum;
        }

        // ---------- Сценарії меню (ввід + виклик + вивід) ----------

        static void RunCostCalculator()
        {
            int quantity = ReadInt("Кількість піц (1–50): ", 1, 50);
            double price = ReadDouble("Ціна однієї піци, грн (1–2000): ", 1, 2000);
            double delivery = ReadDouble("Вартість доставки, грн (0–500): ", 0, 500);

            double cost = CalculateCost(quantity, price, delivery);
            Console.WriteLine();
            Console.WriteLine($"Вартість замовлення: {cost:F2} грн");
        }

        static void RunCostTable()
        {
            int start = ReadInt("Початкова кількість піц (1–50): ", 1, 50);
            int end = ReadInt($"Кінцева кількість піц ({start}–50): ", start, 50);
            int step = ReadInt("Крок (1–50): ", 1, 50);

            Console.WriteLine();
            ShowCostTable(start, end, step);
        }

        // ---------- Таблиці ----------

        static void ShowCostTable(int start, int end, int step)
        {
            if (step <= 0 || end < start)
            {
                Console.WriteLine("Нема чого виводити.");
                return;
            }

            Console.WriteLine($"Ціна піци: {PizzaPrice} грн, доставка: {DeliveryPrice} грн");
            Console.WriteLine("+----------+---------------+");
            Console.WriteLine("| Піц, шт  | Вартість, грн |");
            Console.WriteLine("+----------+---------------+");

            for (int quantity = start; quantity <= end; quantity += step)
            {
                double cost = CalculateCost(quantity, PizzaPrice, DeliveryPrice);
                Console.WriteLine($"| {quantity,8} | {cost,13:F2} |");
            }

            Console.WriteLine("+----------+---------------+");
        }

        static void ShowWorkloadTable()
        {
            string[] cooks = { "Іваненко", "Петренко", "Сидоренко" };
            string[] days = { "Пн", "Вт", "Ср", "Чт", "Пт" };
            double[,] pizzas =
            {
                { 28, 25, 30, 22, 30 },
                { 15, 18, 20, 25, 27 },
                { 10, 12, 14, 9, 20 }
            };

            PrintWorkloadTable(cooks, days, pizzas);
        }

        static void PrintWorkloadTable(string[] cooks, string[] days, double[,] pizzas)
        {
            Console.Write($"{"Кухар",-12}");
            for (int d = 0; d < days.Length; d++)
            {
                Console.Write($"{days[d],5}");
            }
            Console.WriteLine($"{"Разом",8}{"Заван.%",10}");

            for (int c = 0; c < cooks.Length; c++)
            {
                PrintWorkloadRow(cooks[c], pizzas, c);
            }
        }

        static void PrintWorkloadRow(string name, double[,] pizzas, int row)
        {
            Console.Write($"{name,-12}");
            for (int col = 0; col < pizzas.GetLength(1); col++)
            {
                Console.Write($"{pizzas[row, col],5}");
            }

            double total = SumRow(pizzas, row);
            double percent = CalculateLoadPercent(total, DayCapacity * pizzas.GetLength(1));
            Console.WriteLine($"{total,8:F0}{percent,9:F1}%");
        }
    }
}
