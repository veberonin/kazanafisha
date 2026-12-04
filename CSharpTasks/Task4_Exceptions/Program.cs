using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Task4_Exceptions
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

        // Пункт 4: проверки строк с обработкой исключения ValidationException
        static void RunStringsCheck()
        {
            string strFirst = ReadNonEmptyString("Введите 1-ю строку: ");
            string strSecond = ReadNonEmptyString("Введите 2-ю строку: ");

            // 1. Посимвольное совпадение
            try
            {
                ValidateExactMatch(strFirst, strSecond);
                Console.WriteLine("1. Посимвольное совпадение: УСПЕШНО (строки полностью совпадают)");
            }
            catch (ValidationException ex)
            {
                Console.WriteLine("1. Посимвольное совпадение: ОШИБКА — {0}", ex.Message);
            }

            // 2. Совпадение после форматирования (регистр + пробелы)
            try
            {
                ValidateNormalizedMatch(strFirst, strSecond);
                Console.WriteLine("2. Совпадение после форматирования: УСПЕШНО");
            }
            catch (ValidationException ex)
            {
                Console.WriteLine("2. Совпадение после форматирования: ОШИБКА — {0}", ex.Message);
            }

            // 3. Проверка на перевёртыш
            try
            {
                ValidateReverseMatch(strFirst, strSecond);
                Console.WriteLine("3. Проверка на перевёртыш: УСПЕШНО (1-я строка является перевёртышем 2-й)");
            }
            catch (ValidationException ex)
            {
                Console.WriteLine("3. Проверка на перевёртыш: ОШИБКА — {0}", ex.Message);
            }

            // 4. RegExp проверки для каждой строки
            Console.WriteLine("4. Проверка форматов (RegExp):");
            RunSingleStringRegexChecks("Строка 1", strFirst);
            RunSingleStringRegexChecks("Строка 2", strSecond);
            Console.WriteLine();
        }

        // Запуск RegExp-проверок с перехватом ValidationException для одной строки
        static void RunSingleStringRegexChecks(string strLabel, string strText)
        {
            Console.WriteLine("   {0} (\"{1}\"):", strLabel, strText);

            try
            {
                ValidateEmail(strText);
                Console.WriteLine("     - Email: ДА (корректный email)");
            }
            catch (ValidationException ex)
            {
                Console.WriteLine("     - Email: НЕТ ({0})", ex.Message);
            }

            try
            {
                ValidatePhoneNumber(strText);
                Console.WriteLine("     - Телефон: ДА (корректный номер телефона)");
            }
            catch (ValidationException ex)
            {
                Console.WriteLine("     - Телефон: НЕТ ({0})", ex.Message);
            }

            try
            {
                ValidateIpAddress(strText);
                Console.WriteLine("     - IP-адрес: ДА (корректный IP-адрес)");
            }
            catch (ValidationException ex)
            {
                Console.WriteLine("     - IP-адрес: НЕТ ({0})", ex.Message);
            }
        }

        // Проверка 1: генерирует ValidationException, если строки не совпадают посимвольно
        static void ValidateExactMatch(string strFirst, string strSecond)
        {
            if (strFirst != strSecond)
            {
                throw new ValidationException("Строки не совпадают посимвольно.");
            }
        }

        // Проверка 2: генерирует ValidationException, если строки не совпадают после форматирования
        static void ValidateNormalizedMatch(string strFirst, string strSecond)
        {
            string strNormFirst = NormalizeString(strFirst);
            string strNormSecond = NormalizeString(strSecond);

            if (strNormFirst != strNormSecond)
            {
                throw new ValidationException("Строки не совпадают даже без учёта регистра и лишних пробелов.");
            }
        }

        // Приведение регистра и удаление лишних пробелов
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

        // Проверка 3: генерирует ValidationException, если первая строка не перевёртыш второй
        static void ValidateReverseMatch(string strFirst, string strSecond)
        {
            char[] arrChars = strSecond.ToCharArray();
            Array.Reverse(arrChars);
            string strReversed = new string(arrChars);

            if (strFirst != strReversed)
            {
                throw new ValidationException("Первая строка не является перевёртышем второй строки.");
            }
        }

        // Проверка 4.1: генерирует ValidationException, если строка не является email-адресом
        static void ValidateEmail(string strText)
        {
            string strPattern = @"^[a-zA-Z0-9._-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            bool bIsMatch = Regex.IsMatch(strText, strPattern);

            if (!bIsMatch)
            {
                throw new ValidationException("Строка не соответствует формату email-адреса.");
            }
        }

        // Проверка 4.2: генерирует ValidationException, если строка не является телефонным номером
        static void ValidatePhoneNumber(string strText)
        {
            string strPattern = @"^(\+7|8)[\s\-]?\(?[0-9]{3}\)?[\s\-]?[0-9]{3}[\s\-]?[0-9]{2}[\s\-]?[0-9]{2}$";
            bool bIsMatch = Regex.IsMatch(strText, strPattern);

            if (!bIsMatch)
            {
                throw new ValidationException("Строка не соответствует формату телефонного номера.");
            }
        }

        // Проверка 4.3: генерирует ValidationException, если строка не является IP-адресом
        static void ValidateIpAddress(string strText)
        {
            string strPattern = @"^((25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$";
            bool bIsMatch = Regex.IsMatch(strText, strPattern);

            if (!bIsMatch)
            {
                throw new ValidationException("Строка не соответствует формату IPv4-адреса.");
            }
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

        // Чтение даты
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

        // Чтение непустой строки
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
