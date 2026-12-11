using System;
using System.Globalization;

namespace Task2
{
    // =========================================================
    // Интерфейс (см. файл "Интерфейсы.doc"):
    // задаёт "контракт" — любая формула обязана уметь
    // считать себя по аргументу N и знать своё ограничение.
    // =========================================================
    interface IFormula
    {
        long Calculate(long lN);   // расчёт формулы по аргументу N
        long MaxArgument();        // ограничение на аргумент N
    }

    // =========================================================
    // Абстрактный базовый класс (см. файл "Наследование.doc"):
    // хранит ограничение, а сам расчёт оставляет наследнику.
    // =========================================================
    abstract class RecursiveFormula : IFormula
    {
        // protected — поле видно самому классу и его наследникам
        protected long lLimit;

        // Конструктор базового класса, вызывается через base(...)
        protected RecursiveFormula(long lLimit)
        {
            this.lLimit = lLimit;
        }

        public long MaxArgument()
        {
            return lLimit;
        }

        // abstract — реализации здесь нет, её обязан дать наследник
        public abstract long Calculate(long lN);
    }

    // =========================================================
    // Наследник: произведение цифр числа N
    // (индивидуальная формула Шайдуллина Алмаза).
    // =========================================================
    class ProductOfDigits : RecursiveFormula
    {
        // base(...) — вызов конструктора базового класса
        public ProductOfDigits(long lLimit)
            : base(lLimit)
        {
        }

        // РЕКУРСИЯ: метод вызывает сам себя.
        // Базовый случай: в N осталась одна цифра — возвращаем её.
        // Рекурсивный шаг: последняя цифра * произведение остальных цифр.
        public override long Calculate(long lN)
        {
            if (lN < 0)
            {
                throw new Exception("N не может быть отрицательным.");
            }

            if (lN < 10)
            {
                return lN;                          // базовый случай
            }

            long lLast = lN % 10;                   // последняя цифра
            long lRest = Calculate(lN / 10);        // рекурсивный вызов
            return lLast * lRest;
        }
    }

    // =========================================================
    // Класс "отрезок дат" (см. "Классы.doc"): поля + метод
    // вычисления длины пересечения двух отрезков в днях.
    // =========================================================
    class DateRange
    {
        private DateTime dtStart;
        private DateTime dtEnd;

        public DateRange(DateTime dtStart, DateTime dtEnd)
        {
            this.dtStart = dtStart;
            this.dtEnd = dtEnd;
        }

        // Длина пересечения отрезков в днях.
        // ВАЖНО: оба конца отрезка включаются в расчёт,
        // поэтому к разности дней прибавляем единицу.
        // Пример: 12.12-17.12 и 10.12-15.12 пересекаются
        // 12, 13, 14 и 15 декабря, то есть N = 4.
        public int IntersectionDays(DateRange oOther)
        {
            DateTime dtFrom = dtStart;
            if (oOther.dtStart > dtFrom)
            {
                dtFrom = oOther.dtStart;            // позднее из двух начал
            }

            DateTime dtTo = dtEnd;
            if (oOther.dtEnd < dtTo)
            {
                dtTo = oOther.dtEnd;                // раньше из двух концов
            }

            if (dtFrom > dtTo)
            {
                return 0;                           // отрезки не пересекаются
            }

            int iDays = (dtTo - dtFrom).Days + 1;   // +1: оба конца включаем
            return iDays;
        }
    }

    class Program
    {
        // Ограничение на аргумент (требование 4 задания).
        // 999 999 999 — максимум 9 цифр, значит глубина рекурсии
        // не больше 9 вызовов: расчёт мгновенный, точно меньше 3 секунд.
        const long MAX_N = 999999999;

        static void Main()
        {
            bool bRunning = true;

            // Главный цикл: показываем меню, пока пользователь не выберет [0]
            while (bRunning)
            {
                ShowMenu();
                string sChoice = ReadLine("Выберите пункт: ");

                switch (sChoice)
                {
                    case "0":
                        bRunning = false;
                        break;
                    case "1":
                        DoHelloWorld();
                        break;
                    case "2":
                        DoCalc();
                        break;
                    case "3":
                        DoRecursionDate();
                        break;
                    default:
                        Console.WriteLine("Ошибка: такого пункта меню нет!");
                        break;
                }
            }

            Console.WriteLine("Выход из программы.");
        }

        // ---------- Каждый пункт меню — отдельный метод ----------

        // Показать главное меню
        static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("[0] Exit");
            Console.WriteLine("[1] Hello World!");
            Console.WriteLine("[2] Calc: произведение цифр числа N");
            Console.WriteLine("[3] Recursion date");
        }

        // Пункт [1] — Hello World
        static void DoHelloWorld()
        {
            Console.WriteLine("Hello world!");
        }

        // Пункт [2] — N вводится вручную, формула считается рекурсивно
        static void DoCalc()
        {
            Console.WriteLine("Формула: произведение цифр числа N (рекурсия)");
            long lN = ReadN("Введите N: ");
            PrintFormulaResult(lN);
        }

        // Пункт [3] — ввод двух отрезков дат -> длина пересечения N
        // -> та же рекурсивная формула
        static void DoRecursionDate()
        {
            Console.WriteLine("Формат дат: ДД.ММ.ГГГГ (например 12.12.2020)");

            DateTime dtFrom1;
            DateTime dtTo1;
            ReadDateRange("первый", out dtFrom1, out dtTo1);

            DateTime dtFrom2;
            DateTime dtTo2;
            ReadDateRange("второй", out dtFrom2, out dtTo2);

            DateRange oRange1 = new DateRange(dtFrom1, dtTo1);
            DateRange oRange2 = new DateRange(dtFrom2, dtTo2);

            int iN = oRange1.IntersectionDays(oRange2);
            Console.WriteLine("Длина пересечения отрезков: N = {0} дней", iN);

            PrintFormulaResult(iN);
        }

        // ---------- Расчёт формулы вынесен отдельным методом ----------

        static void PrintFormulaResult(long lN)
        {
            ProductOfDigits oFormula = new ProductOfDigits(MAX_N);

            if (lN > oFormula.MaxArgument())
            {
                Console.WriteLine("Ошибка: N = {0} превышает ограничение {1}.",
                                  lN, oFormula.MaxArgument());
                return;
            }

            long lResult = oFormula.Calculate(lN);
            Console.WriteLine("Формула: произведение цифр числа N");
            Console.WriteLine("N = {0}, результат = {1}", lN, lResult);
        }

        // ---------- Ввод и вывод — отдельными методами ----------

        // Чтение одного отрезка дат с проверкой, что конец не раньше начала
        static void ReadDateRange(string sName, out DateTime dtFrom, out DateTime dtTo)
        {
            while (true)
            {
                dtFrom = ReadDate("Начало отрезка (" + sName + "): ");
                dtTo = ReadDate("Конец отрезка (" + sName + "): ");

                if (dtFrom <= dtTo)
                {
                    return;
                }

                Console.WriteLine("Ошибка: конец отрезка раньше его начала.");
                Console.WriteLine("Повторите ввод.");
            }
        }

        // "Typesafe" чтение даты строго в формате ДД.ММ.ГГГГ (требование 5)
        static DateTime ReadDate(string sPrompt)
        {
            while (true)
            {
                string sLine = ReadLine(sPrompt);

                DateTime dtValue;
                bool bParsed = DateTime.TryParseExact(
                    sLine,
                    "dd.MM.yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out dtValue);

                if (bParsed)
                {
                    return dtValue;
                }

                Console.WriteLine("Ошибка: \"{0}\" — неверный формат даты.", sLine);
                Console.WriteLine("Нужно ввести ДД.ММ.ГГГГ, например 12.12.2020.");
            }
        }

        // Чтение аргумента N с контролем корректности и ограничения
        static long ReadN(string sPrompt)
        {
            while (true)
            {
                string sLine = ReadLine(sPrompt);

                long lValue;
                if (!long.TryParse(sLine, out lValue))
                {
                    Console.WriteLine("Ошибка: \"{0}\" не является целым числом.", sLine);
                    continue;
                }

                if (lValue < 0)
                {
                    Console.WriteLine("Ошибка: N не может быть отрицательным.");
                    continue;
                }

                if (lValue > MAX_N)
                {
                    Console.WriteLine("Ошибка: N больше допустимого ограничения {0}.", MAX_N);
                    continue;
                }

                return lValue;
            }
        }

        // Чтение пункта меню
        static string ReadLine(string sPrompt)
        {
            Console.Write(sPrompt);
            return ReadInputLine();
        }

        // "Typesafe" чтение строки (защищено от Ctrl+Z / конца ввода)
        static string ReadInputLine()
        {
            string sLine = Console.ReadLine();

            if (sLine == null)
            {
                Console.WriteLine();
                Console.WriteLine("Ввод прерван. Выход из программы.");
                Environment.Exit(0);
            }

            return sLine.Trim();
        }
    }
}
