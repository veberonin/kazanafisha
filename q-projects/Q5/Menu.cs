using System;

namespace Q5
{
    // ==============================================================
    // ГЛАВНЫЙ «ДИРИЖЁР» ПРИЛОЖЕНИЯ.
    // Создаёт все пункты меню, показывает меню и по switch
    // отправляет управление в нужный пункт.
    // Здесь же — весь ввод данных для пунктов [2], [3], [4]:
    // классы пунктов меню получают уже готовые значения (п.5).
    // ==============================================================
    internal sealed class Menu
    {
        // sealed — от этого класса нельзя наследоваться, он конечный
        public void Run()
        {
            // --- создаём все пункты меню (объекты наследников Task) ---
            ExitTask exitTask = new ExitTask();
            HelloWorldTask helloWorldTask = new HelloWorldTask();
            CalculateTask calculateTask = new CalculateTask();
            RecursionDateTask recursionDateTask = new RecursionDateTask();
            StringsTask stringsTask = new StringsTask();

            // Массив РОДИТЕЛЬСКОГО типа Task хранит объекты всех пунктов.
            // Это и есть полиморфизм: у каждого объекта свой заголовок,
            // но Menu работает с ними единообразно.
            Task[] tasks =
            {
                exitTask,
                helloWorldTask,
                calculateTask,
                recursionDateTask,
                stringsTask
            };

            // Главный цикл: показать меню -> прочитать команду -> switch
            while (true)
            {
                ShowMenu(tasks);
                int num = ConsoleIO.ReadInt("command");
                ConsoleIO.WriteLine($"You entered: {num} ");

                switch (num)
                {
                    case 0:
                        exitTask.Execute();
                        return;                      // выход из программы

                    case 1:
                        helloWorldTask.Execute();
                        break;

                    case 2:
                        RunCalculate(calculateTask);
                        break;

                    case 3:
                        RunRecursionDate(recursionDateTask);
                        break;

                    case 4:
                        RunStrings(stringsTask);
                        break;

                    default:
                        ConsoleIO.WriteLine("This is not a command. Try again!\n");
                        break;
                }
            }
        }

        // Показать меню: у каждого пункта запрашиваем его строку
        // GetMenuLine() — вызов виртуального метода у разных классов
        private static void ShowMenu(Task[] tasks)
        {
            foreach (Task task in tasks)
            {
                ConsoleIO.WriteLine(task.GetMenuLine());
            }
        }

        // ------------------------------------------------------
        // ПУНКТ [2]: чтение X, Y, Z и передача их в CalculateTask.
        // Чтение здесь, а не внутри CalculateTask — требование 5.
        // ------------------------------------------------------
        private static void RunCalculate(CalculateTask task)
        {
            ConsoleIO.WriteLine("\nEnter 3 numbers: ");

            while (true)
            {
                int x = ConsoleIO.ReadInt("X");
                int y = ConsoleIO.ReadInt("Y");
                int z = ConsoleIO.ReadInt("Z");

                try
                {
                    // Проверка корректности: X + Y >= 0 (иначе корень
                    // из отрицательного не существует). Ошибка — бросаем
                    // исключение и спрашиваем значения заново.
                    ExpressionCalc.ValidateSqrt(x, y);
                    task.Execute(x, y, z);          // всё валидно — считаем
                    return;
                }
                catch (NegativeSqrtException ex)
                {
                    ConsoleIO.WriteLine(ex.Message);
                }
            }
        }

        // ------------------------------------------------------
        // ПУНКТ [3]: чтение двух отрезков дат -> в RecursionDateTask
        // ------------------------------------------------------
        private static void RunRecursionDate(RecursionDateTask task)
        {
            ConsoleIO.WriteLine("\nEnter the 1st date interval: ");
            ReadDateRange("1st", out DateTime start1, out DateTime end1);

            ConsoleIO.WriteLine("\nEnter the 2nd date interval: ");
            ReadDateRange("2nd", out DateTime start2, out DateTime end2);

            // Типизированные значения уходят в класс пункта меню (п.5)
            task.Execute(start1, end1, start2, end2);
        }

        // Чтение одного отрезка: конец не может быть раньше начала.
        // out-параметры возвращают обе даты наружу.
        private static void ReadDateRange(string name, out DateTime start, out DateTime end)
        {
            start = ConsoleIO.ReadDate($"start date of the {name} interval");

            while (true)
            {
                end = ConsoleIO.ReadDate($"end date of the {name} interval");

                try
                {
                    DateCalc.ValidateRange(start, end);   // конец >= начало?
                    break;
                }
                catch (InvalidDateRangeException ex)
                {
                    ConsoleIO.WriteLine(ex.Message);      // ошибка -> спросить снова
                }
            }
        }

        // ------------------------------------------------------
        // ПУНКТ [4]: чтение двух строк -> в StringsTask
        // ------------------------------------------------------
        private static void RunStrings(StringsTask task)
        {
            string str1 = ConsoleIO.ReadString("first string");
            string str2 = ConsoleIO.ReadString("second string");

            task.Execute(str1, str2);
        }
    }
}
