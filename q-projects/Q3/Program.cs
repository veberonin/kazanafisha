using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

// ==============================================================
// ЗАДАНИЕ 3 (строки). Шайдуллин Алмаз
// Те же пункты меню [0..3], что в задании 2, плюс [4] Strings:
// сравнение строк и проверка формата (email / телефон / IP).
// ==============================================================
namespace Q3
{
    internal class Program
    {
        // Показать меню (вывод вынесен в отдельный метод, п.6)
        static void ShowMenu()
        {
            Console.WriteLine("[0] Exit");
            Console.WriteLine("[1] Hello World!");
            Console.WriteLine("[2] Calculate: sqrt(X + Y) - Z");
            Console.WriteLine("[3] Recursion date");
            Console.WriteLine("[4] Strings");
        }
        // ГЛАВНОЕ МЕНЮ: цикл while + switch (п.6),
        // каждый пункт меню — отдельный метод (п.6)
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

                    case 4:
                        Strings();
                        break;

                    default:
                        Console.WriteLine("This is not a command. Try again!\n");
                        break;
                }
            }
        }

        // Пункт [0]
        static void Exit()
        {
            Console.WriteLine("Program will be closed now. Bye");
        }

        // Пункт [1]
        static void HelloWorld()
        {
            Console.WriteLine("\nHello World!\n");
        }

        // Typesafe чтение int: int.TryParse — если введено не число,
        // показываем ошибку и спрашиваем заново («проверка на дурака»)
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

        // Пункт [2]: запрос X, Y, Z и расчёт формулы sqrt(X + Y) - Z
        static void Calculate()
        {
            Console.WriteLine("\nEnter 3 numbers: ");
            int x = ReadInt("X");
            int y = ReadInt("Y");
            int z = ReadInt("Z");

            // контроль: корень из отрицательного числа не существует (п.5)
            if (x + y < 0)
            {
                Console.WriteLine("X + Y cannot be negative. Try again!\n");
                return;
            }

            float answer = CalculateExperssion(x, y, z);
            ShowCalculate(x, y, z, answer);
        }

        // Расчёт формулы — отдельная функция (п.6).
        // Math.Sqrt возвращает double — явно приводим к float
        static float CalculateExperssion(int x, int y, int z)
        {
            return (float)Math.Sqrt(x + y) - z;
        }

        // Вывод результата отдельным методом;
        // {answer:F3} = ровно 3 знака после запятой (п.7 задания 1)
        static void ShowCalculate(int x, int y, int z, float answer)
        {
            Console.WriteLine($"\nYou enter x = {x}, y = {y}, z = {z}");
            Console.WriteLine($"Current equation is: sqrt({x} + {y}) - {z}");
            Console.WriteLine($"Result: {answer:F3}\n");
        }

        // ПУНКТ [3]: два отрезка дат -> N = длина пересечения
        // -> рекурсивная формула произведения цифр N
        static void RecursionDate()
        {
            Console.WriteLine("\nEnter the 1st date interval: ");
            ReadDateRange("1st", out DateTime start1, out DateTime end1);

            Console.WriteLine("\nEnter the 2nd date interval: ");
            ReadDateRange("2nd", out DateTime start2, out DateTime end2);

            int n = CalculateOverLapDays(start1, end1, start2, end2);
            Console.WriteLine($"\nNumber of overlapping days: {n}");

            // ОГРАНИЧЕНИЕ НА АРГУМЕНТ (п.4): N <= 999 999 999 —
            // девять цифр, глубина рекурсии <= 9, расчёт мгновенный (< 3 сек)
            const long maxN = 999999999;

            // Если отрезки не пересекаются, N = 0: по базовому случаю
            // произведение цифр числа 0 равно 0 — программа не падает.

            if (n > maxN)
            {
                Console.WriteLine($"N cannot exceed {maxN}");
                Console.WriteLine("The calculation is stopped\n");
                return;
            }
            Console.WriteLine("\nProduct of digits of N:");
            Console.WriteLine(ProductOfDigits(n));   // <-- РЕКУРСИВНЫЙ ВЫЗОВ
            Console.WriteLine();
        }

        // Чтение одного отрезка: конец не может быть раньше начала.
        // out-параметры возвращают обе даты наружу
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


        // Typesafe чтение даты: строго ДД.ММ.ГГГГ через TryParseExact
        // («12/12/2020» и «31.02.2020» не пройдут — просим заново, п.5)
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

        // ДЛИНА ПЕРЕСЕЧЕНИЯ В ДНЯХ (п.1): позднее из начал,
        // раньше из концов; +1 — оба конца отрезка включаем.
        // 12.12-17.12 ∩ 10.12-15.12 = 12,13,14,15 -> N = 4
        static int CalculateOverLapDays(DateTime start1, DateTime end1, DateTime start2, DateTime end2)
        {
            DateTime overlapStart = start1 > start2 ? start1 : start2;
            DateTime overlapEnd = end1 < end2 ? end1 : end2;

            if (overlapStart > overlapEnd)
            {
                return 0;
            }

            return (overlapEnd - overlapStart).Days + 1;
        }

        // ------------------------------------------------------
        // РЕКУРСИВНАЯ ФОРМУЛА: ПРОИЗВЕДЕНИЕ ЦИФР ЧИСЛА N
        // Базовый случай: одна цифра — возвращаем её.
        // Шаг: последняя цифра (n % 10) * произведение цифр
        // остатка (n / 10). Метод вызывает САМ СЕБЯ.
        // Пример: P(123) = 3 * P(12) = 3 * (2 * P(1)) = 6
        // ------------------------------------------------------
        static long ProductOfDigits(long n)
        {
            if (n < 10)
            {
                return n;                               // базовый случай
            }

            return (n % 10) * ProductOfDigits(n / 10);  // рекурсивный шаг
        }

        // ПУНКТ [4]: читает две строки и печатает все проверки
        static void Strings()
        {
            string str1 = ReadString("first string: ");
            string str2 = ReadString("second string: ");

              ShowStringResults(str1, str2);

              ShowFormatResults("First string", str1);
              ShowFormatResults("Second string", str2);
        }

        // Пустую строку не принимаем — просим ввести заново
        static string ReadString(string name)
        {
            while (true)
            {
                Console.Write($"Enter {name}");
                string input = Console.ReadLine();

                if (!string.IsNullOrEmpty(input))
                {
                    return input;
                }

                Console.WriteLine("String cannot be empty. Try again!");
            }
        }

        // Точное сравнение: str1 == str2 (с учётом регистра и пробелов)
        static bool AreEqual(string str1, string str2)
        {
            return str1 == str2; 
        }

        // Нормализация: ToLowerInvariant — нижний регистр,
        // Trim — убрать пробелы по краям,
        // Regex.Replace("\\s+" -> " ") — несколько пробелов подряд в один
        static string NormalizeString(string str)
        {
            str = str.ToLowerInvariant();
            str = str.Trim();
            str = Regex.Replace(str, @"\s+", " ");

            return str;
        }

        // Сравнение ПОСЛЕ нормализации: "Привет  мир" == "привет мир"
        static bool AreNormalizedEqeal(string str1, string str2)
        {
            string newStr1 = NormalizeString(str1);
            string newStr2 = NormalizeString(str2);

            return AreEqual(newStr1, newStr2);
        }

        // Проверка «перевёрнутой» строки: сверяем str1[i]
        // с str2[последний индекс - i]; длины должны совпасть
        static bool AreReversed(string str1, string str2)
        {
            if (str1.Length != str2.Length)
            {
                return false;
            }

            for (int i = 0;  i<str1.Length; i ++)
            {
                if (str1[i] != str2[str2.Length-1-i])
                {
                    return false;
                }
            }

            return true;
        }

        // Регулярное выражение (Regex): строка вида имя@домен.ру
        // Regex.IsMatch возвращает true/false
        static bool IsEmail(string str)
        {
            string pattern = @"\A(?=.{1,254}\z)(?=[^@]{1,64}@)[a-zA-Z0-9][a-zA-Z0-9_%+-]*(?:\.[a-zA-Z0-9_%+-]+)*@(?:[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?\.)+[a-zA-Z]{2,63}\z";
            return Regex.IsMatch(str, pattern);
        }

        // Телефон вида +7 999 123 45 67 или 8(999)123-45-67
        static bool IsPhoneNumber(string str)
        {
            string pattern = @"\A\+?[78] ?(?:\([0-9]{3}\)|[0-9]{3}) ?[0-9]{3}[ -]?[0-9]{2}[ -]?[0-9]{2}\z";
            return Regex.IsMatch(str, pattern);
        }

        // IPv4: 4 числа 0..255 через точку, например 192.168.0.1.
        // octet — один «октет» 0-255, дальше ещё три через точку
        static bool IsIPAddress(string str)
        {
            string octet = @"(25[0-5]|2[0-4][0-9]|1[0-9]{2}|[1-9]?[0-9])";
            string pattern = $@"\A{octet}(\.{octet}){{3}}\z";
            return Regex.IsMatch(str, pattern);
        }

        // Печатает результаты трёх сравнений строк (bool)
        static void ShowStringResults(string str1, string str2)
        {
            Console.WriteLine("\nString comparison:");
            Console.WriteLine($"Exact match: {AreEqual(str1, str2)}");
            Console.WriteLine($"Normalized match: {AreNormalizedEqeal(str1, str2)}");
            Console.WriteLine($"Reverse match: {AreReversed(str1, str2)}");
        }

        // Печатает результаты трёх проверок формата (bool)
        static void ShowFormatResults(string name, string str)
        {
            Console.WriteLine($"\n{name}: {str}");

            Console.WriteLine($"Email: {IsEmail(str)}");
            Console.WriteLine($"Phone number: {IsPhoneNumber(str)}");
            Console.WriteLine($"IP address: {IsIPAddress(str)}");

            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            Menu();
        }
    }
}