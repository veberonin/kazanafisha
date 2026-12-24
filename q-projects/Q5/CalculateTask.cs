namespace Q5
{
    // ==============================================================
    // ПУНКТ МЕНЮ [2]: расчёт индивидуальной формулы sqrt(X + Y) - Z.
    //
    // По заданию 5 (п.5): в классе пункта меню НЕТ чтения данных —
    // x, y, z приходят уже готовыми типизированными параметрами.
    // Расчёты тоже не тут, а в ExpressionCalc (п.3): задача класса —
    // «получил значения -> вызвал вычисление -> напечатал результат».
    // ==============================================================
    internal sealed class CalculateTask : Task
    {
        // Заголовок пункта меню = моя индивидуальная формула
        public CalculateTask() : base(2, "Calculate: sqrt(X + Y) - Z")
        {
        }

        public void Execute(int x, int y, int z)
        {
            double answer = ExpressionCalc.Calculate(x, y, z);
            ShowCalculate(x, y, z, answer);
        }

        // Печать — отдельный приватный метод (одна задача — один метод)
        private static void ShowCalculate(int x, int y, int z, double answer)
        {
            ConsoleIO.WriteLine($"\nYou enter x = {x}, y = {y}, z = {z}");
            ConsoleIO.WriteLine($"Current equation is: sqrt({x} + {y}) - {z}");
            ConsoleIO.WriteLine($"Result: {answer:F3}\n");   // 3 знака после запятой
        }
    }
}
