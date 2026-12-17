using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// ==============================================================
// ЗАДАНИЕ 1. Шайдуллин Алмаз
// Индивидуальная формула: sqrt(X + Y) - Z
// Консольное приложение с меню:
//   [0] Exit
//   [1] Hello World!
//   [2] Calculate: sqrt(X + Y) - Z
// ==============================================================
namespace Q1
{
    internal class Program
    {
        // ------------------------------------------------------
        // ГЛАВНОЕ МЕНЮ
        // Цикл while(true): показываем меню, пока пользователь
        // не нажмёт [0]. После ЛЮБОГО другого пункта управление
        // сюда возвращается снова (требование 1 задания).
        // ------------------------------------------------------
        static void Menu()
        {
            while (true)
            {
                Console.WriteLine("[0] Exit");
                Console.WriteLine("[1] Hello World!");
                Console.WriteLine("[2] Calculate: sqrt(X + Y) - Z");  // моя индивидуальная формула
                Console.Write("Enter command: ");
                string com = Console.ReadLine();

                // int.TryParse — «проверка на дурака» (требование 8):
                // ввели "abc" или пустую строку — НЕ падаем, а просим заново
                if (int.TryParse(com, out int num))
                {
                    Console.WriteLine($"You entered: {num} ");
                    if (num >= 3 || num <= -1)
                    {
                        Console.WriteLine("This is not a command. Try again!\n");
                        continue;
                    }
                    else if (num == 0)
                    {
                        return;                       // выход из программы (п.1)
                    }
                    else if (num == 1)
                    {
                        Console.WriteLine("\nHello World!\n");
                    }
                    else if (num == 2)
                    {
                        Test();                       // расчёт формулы — отдельным методом
                    }
                }
                else
                {
                    Console.WriteLine("This is not a number. Try again!\n");
                    continue;
                }
            }
        }

        // ------------------------------------------------------
        // ВВОД ЦЕЛОГО ЧИСЛА (typesafe чтение)
        // Крутимся в цикле, пока пользователь не введёт
        // настоящее целое число (требования 5 и 8).
        // ------------------------------------------------------
        static int ReadInt(string name)
        {
            while (true)
            {
                Console.WriteLine($"\nEnter {name}: ");

                if (int.TryParse(Console.ReadLine(), out int val))
                {
                    return val;
                }

                Console.WriteLine("Enter a valid integer. Try again!\n");
            }
        }

        // ------------------------------------------------------
        // ПУНКТ [2]: ЗАПРОС ПАРАМЕТРОВ И РАСЧЁТ ФОРМУЛЫ
        // ------------------------------------------------------
        static void Test()
        {
            Console.WriteLine("\nEnter 3 numbers: ");
            int x = ReadInt("X");
            int y = ReadInt("Y");
            int z = ReadInt("Z");   // деления в формуле нет, поэтому
                                    // проверка "Z cannot be zero" не нужна

            // КОНТРОЛЬ КОРРЕКТНОСТИ (требование 5): корень из
            // отрицательного числа не является вещественным.
            // Если X + Y < 0 — сообщение об ошибке и возврат в меню,
            // откуда пункт [2] можно нажать и ввести значения заново.
            // Благодаря этой проверке вывод NaN невозможен (требование 6).
            if (x + y < 0)
            {
                Console.WriteLine("X + Y cannot be negative. Try again!\n");
                return;
            }

            // Формула выводится на экран (требование 4)
            Console.WriteLine($"\nYou enter x = {x}, y = {y}, z = {z}");
            Console.WriteLine($"Current equation is: sqrt({x} + {y}) - {z}");

            // Math.Sqrt возвращает double — явно приводим к float: (float)
            float answer = (float)Math.Sqrt(x + y) - z;

            // F3 = ровно 3 знака после запятой (требование 7), например 3,111
            string fanswer = $"{answer:F3}";
            Console.WriteLine($"{fanswer}\n");
            return;
        }

        static void Main(string[] args)
        {
            Menu();
        }
    }
}
