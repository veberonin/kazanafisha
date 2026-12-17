using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// ==============================================================
// ЗАДАНИЕ 2 (рекурсия). Шайдуллин Алмаз
// Меню:
//   [0] Exit
//   [1] Hello World!
//   [2] Calculate: sqrt(X + Y) - Z        (формула из задания 1)
//   [3] Recursion date                    (моя рекурсивная формула)
//
// Пункт [3]: ввод двух отрезков дат -> N = длина пересечения
// (оба конца включаем) -> РЕКУРСИВНОЕ произведение цифр числа N.
// ==============================================================
namespace Q2
{
    internal class Program
    {
        // Показать меню (требование 6: вывод — отдельным методом)
        static void ShowMenu()
        {
            Console.WriteLine("[0] Exit");
            Console.WriteLine("[1] Hello World!");
            Console.WriteLine("[2] Calculate: sqrt(X + Y) - Z");   // моя индивидуальная формула
            Console.WriteLine("[3] Recursion date");
        }

        // ------------------------------------------------------
        // ГЛАВНОЕ МЕНЮ: цикл + switch (требование 6),
        // каждый пункт меню — отдельный метод (требование 6)
        // ------------------------------------------------------
        static void Menu()
        {
            while (true)
            {
                ShowMenu();
                int num = ReadInt("command");
                Console.WriteLine($"You entered: {num} ");

                switch (num)
                {
                    case 0:
                        Exit();
                        return;

                    case 1:
                        HelloWorld();
                        break;

                    case 2:
                        Calculate();
                        break;

                    case 3:
                        RecursionDate();
                        break;

                    default:
                        Console.WriteLine("This is not a command. Try again!\n");
                        break;
                }
            }
        }

        static void Exit()
        {
            Console.WriteLine("Program will be closed now. Bye");
        }

        static void HelloWorld()
        {
            Console.WriteLine("\nHello World!\n");
        }

        // Typesafe чтение целого числа с «проверкой на дурака»
        static int ReadInt(string name)
        {
            while (true)
            {
                Console.Write($"\nEnter {name}: ");

                if (int.TryParse(Console.ReadLine(), out int val))
                {
                    return val;
                }

                Console.WriteLine("Enter a valid integer. Try again!\n");
            }
        }

        // ------------------------------------------------------
        // ПУНКТ [2]: РАСЧЁТ ФОРМУЛЫ sqrt(X + Y) - Z
        // ------------------------------------------------------
        static void Calculate()
        {
            Console.WriteLine("\nEnter 3 numbers: ");
            int x = ReadInt("X");
            int y = ReadInt("Y");
            int z = ReadInt("Z");      // деления нет — проверка на 0 не нужна

            // контроль: корень из отрицательного числа не существует (п.5)
            if (x + y < 0)
            {
                Console.WriteLine("X + Y cannot be negative. Try again!\n");
                return;
            }

            float answer = CalculateExperssion(x, y, z);
            ShowCalculate(x, y, z, answer);
        }

        // Расчёт формулы вынесен в отдельную функцию (требование 6)
        static float CalculateExperssion(int x, int y, int z)
        {
            return (float)Math.Sqrt(x + y) - z;
        }

        // Вывод результата — отдельным методом
        static void ShowCalculate(int x, int y, int z, float answer)
        {
            Console.WriteLine($"\nYou enter x = {x}, y = {y}, z = {z}");
            Console.WriteLine($"Current equation is: sqrt({x} + {y}) - {z}");
            Console.WriteLine($"Result: {answer:F3}\n");   // 3 знака после запятой
        }

        // ------------------------------------------------------
        // ПУНКТ [3]: ДВА ОТРЕЗКА ДАТ -> N -> РЕКУРСИЯ
        // ------------------------------------------------------
        static void RecursionDate()
        {
            Console.WriteLine("\nEnter the 1st date interval: ");
            ReadDateRange("1st", out DateTime start1, out DateTime end1);

            Console.WriteLine("\nEnter the 2nd date interval: ");
            ReadDateRange("2nd", out DateTime start2, out DateTime end2);

            // N = длина пересечения отрезков в днях (требование 1)
            int n = CalculateOverLapDays(start1, end1, start2, end2);
            Console.WriteLine($"\nNumber of overlapping days: {n}");

            // ОГРАНИЧЕНИЕ НА АРГУМЕНТ (требование 4): N <= 999 999 999.
            // Девять цифр — глубина рекурсии максимум 9 вызовов,
            // расчёт мгновенный, задание требовало не больше 3 секунд.
            const long maxN = 999999999;

            if (n > maxN)
            {
                Console.WriteLine($"N cannot exceed {maxN}");
                Console.WriteLine("The calculation is stopped\n");
                return;
            }

            // Если отрезки не пересекаются, N = 0: по базовому случаю
            // произведение цифр числа 0 равно 0 — программа не падает.

            Console.WriteLine("\nProduct of digits of N:");
            Console.WriteLine(ProductOfDigits(n));   // <-- РЕКУРСИВНЫЙ ВЫЗОВ
            Console.WriteLine();
        }

        // Чтение одного отрезка дат: конец не может быть раньше начала
        static void ReadDateRange(string name, out DateTime start, out DateTime end)
        {
            start = ReadDate($"start date of the {name} interval");
            while (true)
            {
                end = ReadDate($"end date of the interval");
                if (end >= start)
                {
                    break;
                }
                Console.WriteLine("End date cannot be earlier than start date. Try again!\n");
            }
        }

        // Typesafe чтение даты: строго ДД.ММ.ГГГГ (требование 5).
        // TryParseExact не пропустит "12/12/2020" и "31.02.2020" —
        // будет сообщение об ошибке и повторный запрос.
        static DateTime ReadDate(string name)
        {
            while (true)
            {
                Console.Write($"Enter {name} (DD.MM.YYYY): ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Date cannot be empty. Try again!\n");
                    continue;
                }

                if (DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                {
                    return date;
                }

                Console.WriteLine("Invalid date or format. Use DD.MM.YYYY. Try again!\n");
            }
        }

        // ------------------------------------------------------
        // ДЛИНА ПЕРЕСЕЧЕНИЯ ОТРЕЗКОВ В ДНЯХ (требование 1).
        // Берём позднее из двух начал и раньше из двух концов;
        // +1 — потому что ОБА конца отрезка включаются в расчёт.
        // Пример из задания:
        //   12.12.2020-17.12.2020 и 10.12.2020-15.12.2020
        //   пересекаются 12, 13, 14 и 15 декабря -> N = 4.
        // ------------------------------------------------------
        static int CalculateOverLapDays(DateTime start1, DateTime end1, DateTime start2, DateTime end2)
        {
            DateTime overlapStart = start1 > start2 ? start1 : start2;
            DateTime overlapEnd = end1 < end2 ? end1 : end2;

            if (overlapStart > overlapEnd)
            {
                return 0;                       // отрезки не пересекаются
            }

            return (overlapEnd - overlapStart).Days + 1;   // +1: оба конца включаем
        }

        // ------------------------------------------------------
        // РЕКУРСИВНАЯ ФОРМУЛА: ПРОИЗВЕДЕНИЕ ЦИФР ЧИСЛА N
        //
        // Базовый случай: в числе осталась одна цифра — возвращаем её.
        // Рекурсивный шаг: последняя цифра (n % 10) умножается
        // на произведение цифр остатка (n / 10).
        // Метод вызывает САМ СЕБЯ, пока не дойдёт до одной цифры.
        //
        // Пример для N = 123:
        //   P(123) = 3 * P(12)
        //                 P(12) = 2 * P(1)
        //                            P(1) = 1   <- базовый случай
        //   Итого: 3 * 2 * 1 = 6
        // ------------------------------------------------------
        static long ProductOfDigits(long n)
        {
            if (n < 10)
            {
                return n;                                   // базовый случай
            }

            return (n % 10) * ProductOfDigits(n / 10);      // рекурсивный шаг
        }

        static void Main(string[] args)
        {
            Menu();
        }
    }
}
