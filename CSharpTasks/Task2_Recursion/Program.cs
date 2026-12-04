using System;
using System.Globalization;

namespace Task2_Recursion
{
    class Program
    {
        // Ограничение на аргумент N (максимум 36500 дней — 100 лет)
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
        }

        // Пункт 1: вывод Hello world!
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

        // Пункт 3: ввод двух отрезков дат и рекурсивный расчёт произведения цифр N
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

        // Вычисление длины пересечения двух отрезков дат в днях (включая концы отрезков)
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

        // Рекурсивная функция: произведение цифр числа N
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

        // Чтение параметра Y с проверкой (X + Y >= 0)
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

        // Безопасное чтение целого числа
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

        // Безопасное чтение даты в формате ДД.ММ.ГГГГ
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

        // Чтение даты окончания отрезка с проверкой, что она не раньше даты начала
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
    }
}
