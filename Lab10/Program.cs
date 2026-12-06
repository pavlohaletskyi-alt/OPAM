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
            Console.WriteLine("Сервісний центр");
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
    }
}
