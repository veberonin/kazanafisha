using System;

namespace Task1_Formula
{
    class Program
    {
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
                    default:
                        Console.WriteLine("Ошибка: такого пункта меню не существует! Попробуйте снова.");
                        Console.WriteLine();
                        break;
                }
            }
        }

        // Вывод главного меню на экран
        static void PrintMenu()
        {
            Console.WriteLine("[0] Exit");
            Console.WriteLine("[1] Hello World!");
            Console.WriteLine("[2] Calc: sqrt(X + Y) - Z");
        }

        // Пункт 1: вывод Hello world!
        static void RunHelloWorld()
        {
            Console.WriteLine("Hello world!");
            Console.WriteLine();
        }

        // Пункт 2: запрос параметров и расчёт индивидуальной формулы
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

        // Чтение параметра Y с проверкой, чтобы подкоренное выражение (X + Y) было >= 0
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

                Console.WriteLine("Ошибка: сумма (X + Y) не может быть отрицательной (корень из отрицательного числа не существует)!");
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

        // Безопасное чтение целого числа ("проверка на дурака")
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
    }
}
