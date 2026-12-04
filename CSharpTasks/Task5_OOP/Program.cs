using System;

namespace Task5_OOP
{
    class Program
    {
        static void Main(string[] args)
        {
            bool bIsRunning = true;

            while (bIsRunning)
            {
                ShowMainMenu();
                int iChoice = ConsoleHelper.ReadInt("Выберите пункт меню: ");

                switch (iChoice)
                {
                    case 0:
                        ConsoleHelper.PrintLine("Выход из программы...");
                        bIsRunning = false;
                        break;
                    case 1:
                        MenuTask helloTask = new HelloWorldTask();
                        helloTask.Run();
                        break;
                    case 2:
                        MenuTask formulaTask = PrepareFormulaTask();
                        formulaTask.Run();
                        break;
                    case 3:
                        MenuTask recursionTask = PrepareRecursionDateTask();
                        recursionTask.Run();
                        break;
                    case 4:
                        MenuTask stringsTask = PrepareStringsTask();
                        stringsTask.Run();
                        break;
                    default:
                        ConsoleHelper.PrintError("такого пункта меню не существует! Выберите число от 0 до 4.");
                        ConsoleHelper.PrintEmptyLine();
                        break;
                }
            }
        }

        // Отображение главного меню приложения
        static void ShowMainMenu()
        {
            ConsoleHelper.PrintLine("[0] Exit");
            ConsoleHelper.PrintLine("[1] Hello World!");
            ConsoleHelper.PrintLine("[2] Calc: " + FormulaCalc.FormulaExpression);
            ConsoleHelper.PrintLine("[3] Recursion date");
            ConsoleHelper.PrintLine("[4] Strings");
        }

        // Чтение аргументов X, Y, Z и создание объекта пункта меню FormulaTask
        static MenuTask PrepareFormulaTask()
        {
            ConsoleHelper.PrintLine("Формула: " + FormulaCalc.FormulaExpression);

            int iX = ConsoleHelper.ReadInt("Введите целое число X: ");
            int iY = ReadValidParameterY(iX);
            int iZ = ConsoleHelper.ReadInt("Введите целое число Z: ");

            MenuTask task = new FormulaTask(iX, iY, iZ);
            return task;
        }

        // Повторный запрос Y, если сумма X + Y отрицательна
        static int ReadValidParameterY(int iX)
        {
            while (true)
            {
                int iY = ConsoleHelper.ReadInt("Введите целое число Y: ");

                try
                {
                    FormulaCalc.ValidateSumNonNegative(iX, iY);
                    return iY;
                }
                catch (CalculationException ex)
                {
                    ConsoleHelper.PrintError(ex.Message);
                    ConsoleHelper.PrintLine("Пожалуйста, введите другое значение Y.");
                }
            }
        }

        // Чтение двух отрезков дат и создание объекта пункта меню RecursionDateTask
        static MenuTask PrepareRecursionDateTask()
        {
            DateTime dtStart1 = ConsoleHelper.ReadDate("Введите начало 1-го отрезка (ДД.ММ.ГГГГ): ");
            DateTime dtEnd1 = ReadValidEndDate("Введите конец 1-го отрезка (ДД.ММ.ГГГГ): ", dtStart1);

            DateTime dtStart2 = ConsoleHelper.ReadDate("Введите начало 2-го отрезка (ДД.ММ.ГГГГ): ");
            DateTime dtEnd2 = ReadValidEndDate("Введите конец 2-го отрезка (ДД.ММ.ГГГГ): ", dtStart2);

            MenuTask task = new RecursionDateTask(dtStart1, dtEnd1, dtStart2, dtEnd2);
            return task;
        }

        // Повторный запрос даты окончания, если она раньше даты начала
        static DateTime ReadValidEndDate(string strPrompt, DateTime dtStart)
        {
            while (true)
            {
                DateTime dtEnd = ConsoleHelper.ReadDate(strPrompt);

                try
                {
                    DigitProductCalc.ValidateDateSegment(dtStart, dtEnd);
                    return dtEnd;
                }
                catch (CalculationException ex)
                {
                    ConsoleHelper.PrintError(ex.Message);
                    ConsoleHelper.PrintLine("Пожалуйста, введите дату конца отрезка заново.");
                }
            }
        }

        // Чтение двух строк и создание объекта пункта меню StringsTask
        static MenuTask PrepareStringsTask()
        {
            string strFirst = ConsoleHelper.ReadNonEmptyString("Введите 1-ю строку: ");
            string strSecond = ConsoleHelper.ReadNonEmptyString("Введите 2-ю строку: ");

            MenuTask task = new StringsTask(strFirst, strSecond);
            return task;
        }
    }
}
