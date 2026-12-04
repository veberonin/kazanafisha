using System;

namespace Task5_OOP
{
    // Класс пункта меню [2] Calc: sqrt(X + Y) - Z
    // Принимает уже прочитанные типизированные параметры X, Y, Z.
    public class FormulaTask : MenuTask
    {
        private int iX;
        private int iY;
        private int iZ;

        public FormulaTask(int iX, int iY, int iZ) : base("Calc: " + FormulaCalc.FormulaExpression)
        {
            this.iX = iX;
            this.iY = iY;
            this.iZ = iZ;
        }

        protected override void Execute()
        {
            ConsoleHelper.PrintLine("Расчётная формула: " + FormulaCalc.FormulaExpression);

            try
            {
                FormulaCalc calculator = new FormulaCalc(iX, iY, iZ);
                double dResult = calculator.Calculate();
                string strOutput = string.Format(
                    "Результат: sqrt({0} + {1}) - {2} = {3:f3}",
                    iX,
                    iY,
                    iZ,
                    dResult
                );
                ConsoleHelper.PrintLine(strOutput);
            }
            catch (CalculationException ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
        }
    }
}
