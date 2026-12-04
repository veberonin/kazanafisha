using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Task3_Strings
{
    class Program
    {
        const int MaxDaysLimit = 36500;

        static void Main(string[] args)
        {
            bool bIsRunning = true;

            while (bIsRunning)
            {
                PrintMenu();
                int iChoice = ReadInt("Выберите пункт меню: ");

                switch (iChoice)
                {
                    case 0:
                        Console.WriteLine("Выход из программы...");
                        bIsRunning = false;
                        break;
                    case 1:
                        RunHelloWorld();
                        break;
                    case 2:
                        RunFormulaCalc();
                        break;
                    case 3:
                        RunRecursionDate();
                        break;
                    case 4:
                        RunStringsCheck();
                        break;
                    default:
                        Console.WriteLine("Ошибка: такого пункта меню не существует! Попробуйте снова.");
                        Console.WriteLine();
                        break;
                }
            }
        }

        // Вывод главного меню
        static void PrintMenu()
        {
            Console.WriteLine("[0] Exit");
            Console.WriteLine("[1] Hello World!");
            Console.WriteLine("[2] Calc: sqrt(X + Y) - Z");
            Console.WriteLine("[3] Recursion date");
            Console.WriteLine("[4] Strings");
        }

        // Пункт 1: Hello world!
        static void RunHelloWorld()
        {
            Console.WriteLine("Hello world!");
            Console.WriteLine();
        }

        // Пункт 2: расчёт формулы sqrt(X + Y) - Z
        static void RunFormulaCalc()
        {
            Console.WriteLine("Расчётная формула: sqrt(X + Y) - Z");

            int iX = ReadInt("Введите целое число X: ");
            int iY = ReadValidY(iX);
            int iZ = ReadInt("Введите целое число Z: ");

            double dResult = CalcFormula(iX, iY, iZ);
            Console.WriteLine("Результат: sqrt({0} + {1}) - {2} = {3:f3}", iX, iY, iZ, dResult);
            Console.WriteLine();
        }

        // Пункт 3: рекурсивный расчёт по пересечению дат
        static void RunRecursionDate()
        {
            Console.WriteLine("Расчёт пересечения двух отрезков дат (формат ДД.ММ.ГГГГ)");
            Console.WriteLine("Рекурсивная функция: Произведение цифр числа N");

            DateTime dtStart1 = ReadDate("Введите начало 1-го отрезка (ДД.ММ.ГГГГ): ");
            DateTime dtEnd1 = ReadEndDate("Введите конец 1-го отрезка (ДД.ММ.ГГГГ): ", dtStart1);

            DateTime dtStart2 = ReadDate("Введите начало 2-го отрезка (ДД.ММ.ГГГГ): ");
            DateTime dtEnd2 = ReadEndDate("Введите конец 2-го отрезка (ДД.ММ.ГГГГ): ", dtStart2);

            int iDays = GetIntersectionDays(dtStart1, dtEnd1, dtStart2, dtEnd2);

            if (iDays == 0)
            {
                Console.WriteLine("Отрезки дат не пересекаются (N = 0 дней).");
                int iZeroProduct = CalcDigitProduct(0);
                Console.WriteLine("Произведение цифр числа N (0) = {0}", iZeroProduct);
                Console.WriteLine();
                return;
            }

            if (iDays > MaxDaysLimit)
            {
                Console.WriteLine("Ошибка: длина пересечения N = {0} превышает установленное ограничение ({1} дней)!", iDays, MaxDaysLimit);
                Console.WriteLine();
                return;
            }

            int iProduct = CalcDigitProduct(iDays);
            Console.WriteLine("Длина пересечения отрезков N = {0} дн.", iDays);
            Console.WriteLine("Произведение цифр числа {0} равно: {1}", iDays, iProduct);
            Console.WriteLine();
        }

        // Пункт 4: ввод двух строк и вывод результатов 4 проверок
        static void RunStringsCheck()
        {
            string strFirst = ReadNonEmptyString("Введите 1-ю строку: ");
            string strSecond = ReadNonEmptyString("Введите 2-ю строку: ");

            bool bExact = IsExactMatch(strFirst, strSecond);
            bool bNormalized = IsNormalizedMatch(strFirst, strSecond);
            bool bReverse = IsReverseMatch(strFirst, strSecond);

            Console.WriteLine("1. Посимвольное совпадение: {0}", FormatBool(bExact));
            Console.WriteLine("2. Совпадение без учёта регистра и лишних пробелов: {0}", FormatBool(bNormalized));
            Console.WriteLine("3. Первая строка — перевёртыш второй: {0}", FormatBool(bReverse));
            Console.WriteLine("4. Проверка по регулярным выражениям (RegExp):");

            PrintRegexReport("Строка 1", strFirst);
            PrintRegexReport("Строка 2", strSecond);
            Console.WriteLine();
        }

        // Вывод результатов RegExp-проверок для одной строки
        static void PrintRegexReport(string strLabel, string strText)
        {
            bool bEmail = IsEmail(strText);
            bool bPhone = IsPhoneNumber(strText);
            bool bIp = IsIpAddress(strText);

            Console.WriteLine("   {0} (\"{1}\"):", strLabel, strText);
            Console.WriteLine("     - Email: {0}", FormatBool(bEmail));
            Console.WriteLine("     - Телефон: {0}", FormatBool(bPhone));
            Console.WriteLine("     - IP-адрес: {0}", FormatBool(bIp));
        }

        // Проверка 1: совпадают ли строки посимвольно
        static bool IsExactMatch(string strFirst, string strSecond)
        {
            return strFirst == strSecond;
        }

        // Проверка 2: совпадают ли строки после приведения регистра и удаления лишних пробелов
        static bool IsNormalizedMatch(string strFirst, string strSecond)
        {
            string strNormFirst = NormalizeString(strFirst);
            string strNormSecond = NormalizeString(strSecond);
            return strNormFirst == strNormSecond;
        }

        // Приведение строки к нижнему регистру и удаление крайних и дублирующихся пробелов
        static string NormalizeString(string strText)
        {
            string strResult = strText.Trim();
            strResult = strResult.ToLower();

            while (strResult.Contains("  "))
            {
                strResult = strResult.Replace("  ", " ");
            }

            return strResult;
        }

        // Проверка 3: является ли первая строка перевёртышем второй
        static bool IsReverseMatch(string strFirst, string strSecond)
        {
            if (strFirst.Length != strSecond.Length)
            {
                return false;
            }

            char[] arrChars = strSecond.ToCharArray();
            Array.Reverse(arrChars);
            string strReversed = new string(arrChars);
            return strFirst == strReversed;
        }

        // Проверка RegExp: является ли строка email-адресом
        static bool IsEmail(string strText)
        {
            string strPattern = @"^[a-zA-Z0-9._-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            return Regex.IsMatch(strText, strPattern);
        }

        // Проверка RegExp: является ли строка телефонным номером
        static bool IsPhoneNumber(string strText)
        {
            string strPattern = @"^(\+7|8)[\s\-]?\(?[0-9]{3}\)?[\s\-]?[0-9]{3}[\s\-]?[0-9]{2}[\s\-]?[0-9]{2}$";
            return Regex.IsMatch(strText, strPattern);
        }

        // Проверка RegExp: является ли строка IPv4-адресом
        static bool IsIpAddress(string strText)
        {
            string strPattern = @"^((25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$";
            return Regex.IsMatch(strText, strPattern);
        }

        // Форматирование булевого значения в ДА / НЕТ
        static string FormatBool(bool bValue)
        {
            if (bValue)
            {
                return "ДА";
            }
            return "НЕТ";
        }

        // Пересечение двух отрезков дат (включая границы)
        static int GetIntersectionDays(DateTime dtStart1, DateTime dtEnd1, DateTime dtStart2, DateTime dtEnd2)
        {
            DateTime dtMaxStart = dtStart1;
            if (dtStart2 > dtMaxStart)
            {
                dtMaxStart = dtStart2;
            }

            DateTime dtMinEnd = dtEnd1;
            if (dtEnd2 < dtMinEnd)
            {
                dtMinEnd = dtEnd2;
            }

            if (dtMaxStart > dtMinEnd)
            {
                return 0;
            }

            TimeSpan tsDiff = dtMinEnd - dtMaxStart;
            int iDays = tsDiff.Days + 1;
            return iDays;
        }

        // Рекурсивное произведение цифр числа N
        static int CalcDigitProduct(int iNumber)
        {
            if (iNumber < 10)
            {
                return iNumber;
            }

            int iLastDigit = iNumber % 10;
            int iRestProduct = CalcDigitProduct(iNumber / 10);
            int iResult = iLastDigit * iRestProduct;
            return iResult;
        }

        // Чтение Y с проверкой (X + Y >= 0)
        static int ReadValidY(int iX)
        {
            while (true)
            {
                int iY = ReadInt("Введите целое число Y: ");
                long lSum = (long)iX + iY;

                if (lSum >= 0)
                {
                    return iY;
                }

                Console.WriteLine("Ошибка: сумма (X + Y) не может быть отрицательной!");
                Console.WriteLine("Введите корректное значение Y заново.");
            }
        }

        // Вычисление формулы sqrt(X + Y) - Z
        static double CalcFormula(int iX, int iY, int iZ)
        {
            double dSum = (double)iX + iY;
            double dResult = Math.Sqrt(dSum) - iZ;
            return dResult;
        }

        // Чтение целого числа
        static int ReadInt(string strPrompt)
        {
            while (true)
            {
                Console.Write(strPrompt);
                string strInput = Console.ReadLine();
                int iValue;

                if (int.TryParse(strInput, out iValue))
                {
                    return iValue;
                }

                Console.WriteLine("Ошибка: введено недопустимое значение! Введите целое число.");
            }
        }

        // Чтение даты в формате ДД.ММ.ГГГГ
        static DateTime ReadDate(string strPrompt)
        {
            while (true)
            {
                Console.Write(strPrompt);
                string strInput = Console.ReadLine();
                DateTime dtValue;

                bool bParsed = DateTime.TryParseExact(
                    strInput,
                    "dd.MM.yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out dtValue
                );

                if (bParsed)
                {
                    return dtValue;
                }

                Console.WriteLine("Ошибка: неверный формат даты! Введите дату в формате ДД.ММ.ГГГГ (например, 12.12.2020).");
            }
        }

        // Чтение даты конца отрезка
        static DateTime ReadEndDate(string strPrompt, DateTime dtStart)
        {
            while (true)
            {
                DateTime dtEnd = ReadDate(strPrompt);

                if (dtEnd >= dtStart)
                {
                    return dtEnd;
                }

                Console.WriteLine("Ошибка: конец отрезка не может быть раньше его начала! Повторите ввод.");
            }
        }

        // Чтение непустой строки (без удаления пробелов, чтобы работала проверка пробелов)
        static string ReadNonEmptyString(string strPrompt)
        {
            while (true)
            {
                Console.Write(strPrompt);
                string strInput = Console.ReadLine();

                if (strInput != null && strInput.Length > 0)
                {
                    return strInput;
                }

                Console.WriteLine("Ошибка: строка не может быть пустой! Повторите ввод.");
            }
        }
    }
}
