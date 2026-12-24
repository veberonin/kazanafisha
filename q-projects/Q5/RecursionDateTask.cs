using System;

namespace Q5
{
    // ==============================================================
    // ПУНКТ МЕНЮ [3]: два отрезка дат -> N -> рекурсивная формула
    // произведения цифр числа N (моя индивидуальная тема).
    //
    // Чтения данных тут НЕТ (п.5): четыре даты приходят готовыми.
    // Расчёты — в DateCalc и RecursionCalc (п.3).
    // ==============================================================
    internal sealed class RecursionDateTask : Task
    {
        public RecursionDateTask() : base(3, "Recursion date")
        {
        }

        public void Execute(DateTime start1, DateTime end1, DateTime start2, DateTime end2)
        {
            // N = длина пересечения отрезков в днях (п.1 задания 2)
            int n = DateCalc.CalculateOverlapDays(start1, end1, start2, end2);
            ConsoleIO.WriteLine($"\nNumber of overlapping days: {n}");

            if (n == 0)
            {
                // Отрезки не пересекаются: рекурсия не нужна
                // (произведение цифр 0 и так было бы равно 0)
                ConsoleIO.WriteLine("Date intervals do not overlap\n");
                return;
            }

            try
            {
                // Ограничение на аргумент (п.4 задания 2) — проверяем
                // ДО входа в рекурсию
                RecursionCalc.ValidateArgument(n);

                // РЕКУРСИВНЫЙ ВЫЗОВ: произведение цифр N
                long result = RecursionCalc.ProductOfDigits(n);

                ConsoleIO.WriteLine("\nProduct of digits of N:");
                ConsoleIO.WriteLine(result.ToString());
            }
            catch (RecursionLimitException ex)
            {
                // N оказалось слишком большим — сообщаем и останавливаемся
                ConsoleIO.WriteLine(ex.Message);
                ConsoleIO.WriteLine("The calculation is stopped\n");
            }
        }
    }
}
