using System;
using System.Globalization;
using System.Text;

namespace ServiceCenter
{
    internal class Program
    {
        // ---------- Сховище: паралельні масиви ----------
        const int Capacity = 100;
        static int[] ids = new int[Capacity];
        static string[] clients = new string[Capacity];
        static string[] devices = new string[Capacity];
        static DateTime[] accepted = new DateTime[Capacity];
        static double[] costs = new double[Capacity];
        static int[] statusIds = new int[Capacity];
        static int count = 0;
        static int nextId = 1;

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n=== Сервісний центр ===");
                Console.WriteLine("1 — Показати всі записи");
                Console.WriteLine("2 — Додати запис");
                Console.WriteLine("3 — Заповнити тестовими даними");
                Console.WriteLine("0 — Вихід");
                int choice = ReadInt("Ваш вибір: ", 0, 3);

                switch (choice)
                {
                    case 1:
                        ShowAll();
                        break;
                    case 2:
                        AddRequest();
                        break;
                    case 3:
                        FillSampleData();
                        break;
                    case 0:
                        Console.WriteLine("До побачення!");
                        return;
                }
            }
        }

        // ---------- Введення з перевіркою ----------
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out int value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Потрібне ціле число від {min} до {max}.");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (input != null)
                {
                    // приймаємо і кому, і крапку
                    input = input.Trim().Replace(',', '.');
                }
                if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                    && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Потрібне число від {min} до {max}.");
            }
        }

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (input != null)
                {
                    input = input.Trim();
                    if (input.Length > 0)
                    {
                        return input;
                    }
                }
                Console.WriteLine("Рядок не може бути порожнім.");
            }
        }

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out DateTime value)
                    && value.Year >= 2000 && value <= DateTime.Today)
                {
                    return value;
                }
                Console.WriteLine("Введіть дату у форматі дд.мм.рррр (від 2000 року і не пізніше сьогодні).");
            }
        }

        // ---------- Додавання запису ----------
        static void AddRequest()
        {
            // Перевірка на заповненість — ДО введення і запису
            if (count == Capacity)
            {
                Console.WriteLine("Сховище заповнене, видаліть щось зайве.");
                return;
            }

            // Спершу збираємо все в локальні змінні...
            string client = ReadText("Клієнт: ");
            string device = ReadText("Пристрій: ");
            DateTime date = ReadDate("Дата прийому (дд.мм.рррр): ");
            double cost = ReadDouble("Вартість: ", 0, 100000);
            int status = ReadInt("Код статусу (1–4): ", 1, 4);

            // ...і лише потім пишемо в усі масиви під одним індексом
            ids[count] = nextId;
            clients[count] = client;
            devices[count] = device;
            accepted[count] = date;
            costs[count] = cost;
            statusIds[count] = status;

            count++;
            nextId++;

            Console.WriteLine($"Додано заявку №{ids[count - 1]}.");
        }

        // ---------- Виведення таблицею ----------
        static void ShowAll()
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine($"{"№",4}{"Клієнт",-20}{"Пристрій",-22}{"Дата",12}{"Вартість",12}{"Статус",8}");
            Console.WriteLine(new string('-', 78));

            for (int i = 0; i < count; i++)
            {
                string date = accepted[i].ToString("dd.MM.yyyy");
                string cost = costs[i].ToString("F2", CultureInfo.InvariantCulture);
                Console.WriteLine($"{ids[i],4}{clients[i],-20}{devices[i],-22}{date,12}{cost,12}{statusIds[i],8}");
            }

            Console.WriteLine($"\nЗаписів: {count}.");

            // Виведенням займається той, хто викликає, а не метод підсумку
            double total = CalcTotal(costs, count);
            double average = CalcAverage(costs, count);
            Console.WriteLine($"Загальна вартість ремонтів: {total.ToString("F2", CultureInfo.InvariantCulture)}");
            Console.WriteLine($"Середня вартість заявки: {average.ToString("F2", CultureInfo.InvariantCulture)}");
        }

        // ---------- Підсумки (нічого не виводять, лише повертають число) ----------
        static double CalcTotal(double[] values, int n)
        {
            double sum = 0;
            for (int i = 0; i < n; i++)
            {
                sum += values[i];
            }
            return sum;
        }

        static double CalcAverage(double[] values, int n)
        {
            if (n == 0)
            {
                return 0; // порожнє сховище — без ділення на нуль
            }
            return CalcTotal(values, n) / n;
        }

        // ---------- Тестові дані ----------
        static void FillSampleData()
        {
            string[] sampleClients = { "Іваненко О.", "Петренко М.", "Коваль І.", "Шевченко Т.", "Бондар А.", "Мельник Ю." };
            string[] sampleDevices = { "Lenovo IdeaPad 3", "ASUS VivoBook 15", "HP Pavilion 14", "Acer Aspire 5", "Dell Inspiron 15", "MacBook Air M1" };
            int[] sampleDays = { 3, 10, 17, 22, 5, 12 };      // день місяця
            int[] sampleMonths = { 9, 9, 10, 10, 11, 11 };    // місяць
            double[] sampleCosts = { 850.50, 1200, 450, 2300.75, 600, 3100 };
            int[] sampleStatuses = { 4, 2, 1, 3, 2, 1 };

            int added = 0;
            for (int i = 0; i < sampleClients.Length; i++)
            {
                if (count == Capacity)
                {
                    Console.WriteLine("Сховище заповнене, решту тестових записів не додано.");
                    break;
                }

                ids[count] = nextId;
                clients[count] = sampleClients[i];
                devices[count] = sampleDevices[i];
                accepted[count] = new DateTime(2026, sampleMonths[i], sampleDays[i]);
                costs[count] = sampleCosts[i];
                statusIds[count] = sampleStatuses[i];

                count++;
                nextId++;
                added++;
            }

            Console.WriteLine($"Додано тестових записів: {added}.");
        }
    }
}
