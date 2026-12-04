using System;

namespace Task5_OOP
{
    // Отдельный класс для вычисления индивидуальной формулы: sqrt(X + Y) - Z
    public class FormulaCalc
    {
        public const string FormulaExpression = "sqrt(X + Y) - Z";

        private int iX;
        private int iY;
        private int iZ;

        public FormulaCalc(int iX, int iY, int iZ)
        {
            ValidateSumNonNegative(iX, iY);
            this.iX = iX;
            this.iY = iY;
            this.iZ = iZ;
        }

        public int X
        {
            get
            {
                return iX;
            }
            set
            {
                ValidateSumNonNegative(value, iY);
                iX = value;
            }
        }

        public int Y
        {
            get
            {
                return iY;
            }
            set
            {
                ValidateSumNonNegative(iX, value);
                iY = value;
            }
        }

        public int Z
        {
            get
            {
                return iZ;
            }
            set
            {
                iZ = value;
            }
        }

        public static void ValidateSumNonNegative(int iX, int iY)
        {
            long lSum = (long)iX + iY;
            if (lSum < 0)
            {
                throw new CalculationException("Подкоренное выражение (X + Y) меньше нуля! Квадратный корень из отрицательного числа не существует.");
            }
        }

        public double Calculate()
        {
            ValidateSumNonNegative(iX, iY);
            double dSum = (double)iX + iY;
            double dResult = Math.Sqrt(dSum) - iZ;
            return dResult;
        }
    }
}
