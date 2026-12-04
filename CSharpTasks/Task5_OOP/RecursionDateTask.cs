using System;

namespace Task5_OOP
{
    // Класс пункта меню [3] Recursion date
    // Принимает типизированные даты двух отрезков и использует DigitProductCalc для вычислений.
    public class RecursionDateTask : MenuTask
    {
        private DateTime dtStart1;
        private DateTime dtEnd1;
        private DateTime dtStart2;
        private DateTime dtEnd2;

        public RecursionDateTask(
            DateTime dtStart1,
            DateTime dtEnd1,
            DateTime dtStart2,
            DateTime dtEnd2
        ) : base("Recursion date: Произведение цифр числа N")
        {
            this.dtStart1 = dtStart1;
            this.dtEnd1 = dtEnd1;
            this.dtStart2 = dtStart2;
            this.dtEnd2 = dtEnd2;
        }

        protected override void Execute()
        {
            DigitProductCalc calculator = new DigitProductCalc();

            try
            {
                int iDays = calculator.GetIntersectionDays(dtStart1, dtEnd1, dtStart2, dtEnd2);

                if (iDays == 0)
                {
                    ConsoleHelper.PrintLine("Отрезки дат не пересекаются (N = 0 дней).");
                }
                else
                {
                    ConsoleHelper.PrintLine("Длина пересечения отрезков N = " + iDays + " дн.");
                }

                int iProduct = calculator.CalcDigitProduct(iDays);
                ConsoleHelper.PrintLine("Произведение цифр числа " + iDays + " равно: " + iProduct);
            }
            catch (CalculationException ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
        }
    }
}
