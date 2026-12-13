using System;
using System.Text;

namespace Pizzeria
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;

            while (running)
            {
                Console.WriteLine("=== Піцерія ===");
                Console.WriteLine("1 — довідка про застосунок");
                Console.WriteLine("2 — вартість піци залежно від діаметра");
                Console.WriteLine("3 — замовлення за розмірами й днями");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                                     case "1":
                     ShowAbout();
                     Pause();
                     break;
                 case "2":
                 case "3":
                     Console.WriteLine("Поки не зроблено.");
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
            Console.WriteLine("Тема: Піцерія.");
            Console.WriteLine("Головна сутність: Позиція меню. Полів: 7.");
            Console.WriteLine("Довідник: Розмір.");
            Console.WriteLine();
            Console.WriteLine("Поля сутності «Позиція меню»:");
            Console.WriteLine("  int    — код");
            Console.WriteLine("  string — назва");
            Console.WriteLine("  int    — код розміру (з довідника «Розмір»)");
            Console.WriteLine("  double — ціна");
            Console.WriteLine("  int    — час приготування (хв)");
            Console.WriteLine("  string — склад");
            Console.WriteLine("  bool   — чи вегетаріанська");
            Console.WriteLine();
            Console.WriteLine("Підсумкова величина: середній чек і найпопулярніші позиції.");
        }
    }
}