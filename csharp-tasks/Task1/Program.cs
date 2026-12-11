using System;
using System.Globalization;

namespace Task1
{
    // =========================================================
    // Класс-калькулятор (см. файл "Классы.doc"):
    // хранит параметры X, Y, Z и умеет считать формулу.
    // =========================================================
    class Calculator
    {
        // Поля класса. private — их видит только сам класс
        // (инкапсуляция, модификаторы доступа из "Классы.doc").
        private int iX;
        private int iY;
        private int iZ;

        // Конструктор — вызывается в момент new Calculator(...)
        // this.iX = iX : "this" — это текущий объект (см. "Классы.doc").
        public Calculator(int iX, int iY, int iZ)
        {
            this.iX = iX;
            this.iY = iY;
            this.iZ = iZ;
        }

        // Проверка корректности: корень из отрицательного числа
        // не является вещественным (требование 5 задания).
        public bool CanCalculate()
        {
            return iX + iY >= 0;
        }

        // Сама формула индивидуального задания: sqrt(X + Y) - Z
        public double Calc()
        {
            return Math.Sqrt(iX + iY) - iZ;
        }

        // Текст формулы — чтобы вывести её на экран (требование 4).
        public string FormulaText()
        {
            return "sqrt(X + Y) - Z";
        }
    }

    class Program
    {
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
            Console.WriteLine("[2] Calc: sqrt(X + Y) - Z");
        }

        // Пункт [1] — Hello World
        static void DoHelloWorld()
        {
            Console.WriteLine("Hello world!");
        }

        // Пункт [2] — запрос параметров и расчёт формулы
        static void DoCalc()
        {
            Console.WriteLine("Формула: sqrt(X + Y) - Z");

            bool bReady = false;
            while (!bReady)
            {
                int iX = ReadInt("Введите X: ");
                int iY = ReadInt("Введите Y: ");
                int iZ = ReadInt("Введите Z: ");

                Calculator oCalc = new Calculator(iX, iY, iZ);

                if (!oCalc.CanCalculate())
                {
                    Console.WriteLine("Ошибка: X + Y = {0} меньше нуля.", iX + iY);
                    Console.WriteLine("Корень из отрицательного числа не является вещественным.");
                    Console.WriteLine("Повторите ввод.");
                }
                else
                {
                    double dResult = oCalc.Calc();
                    Console.WriteLine("Формула: {0}", oCalc.FormulaText());
                    Console.WriteLine("Результат: {0}", FormatThree(dResult));
                    bReady = true;
                }
            }
        }

        // ---------- Вспомогательные методы: ввод и вывод ----------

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

        // Чтение пункта меню
        static string ReadLine(string sPrompt)
        {
            Console.Write(sPrompt);
            return ReadInputLine();
        }

        // Чтение целого числа с "проверкой на дурака" (требование 8):
        // мусор вводим — показываем ошибку и спрашиваем снова.
        static int ReadInt(string sPrompt)
        {
            while (true)
            {
                string sLine = ReadLine(sPrompt);

                int iValue;
                if (int.TryParse(sLine, out iValue))
                {
                    return iValue;
                }

                Console.WriteLine("Ошибка: \"{0}\" не является целым числом.", sLine);
                Console.WriteLine("Попробуйте ещё раз.");
            }
        }

        // Формат результата: ровно 3 знака после запятой, разделитель —
        // запятая, как в примере задания (3,111). Точку меняем на запятую
        // вручную, чтобы вывод не зависел от настроек ОС.
        static string FormatThree(double dValue)
        {
            string sResult = dValue.ToString("F3", CultureInfo.InvariantCulture);
            return sResult.Replace('.', ',');
        }
    }
}
