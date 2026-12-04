using System;

namespace Task5_OOP
{
    // Отдельный класс с вычислениями для пересечения отрезков дат и рекурсивного произведения цифр числа N
    public class DigitProductCalc
    {
        public const int MaxDaysLimit = 36500;

        public static void ValidateDateSegment(DateTime dtStart, DateTime dtEnd)
        {
            if (dtEnd < dtStart)
            {
                throw new CalculationException("Дата конца отрезка не может быть раньше даты начала отрезка.");
            }
        }

        public int GetIntersectionDays(DateTime dtStart1, DateTime dtEnd1, DateTime dtStart2, DateTime dtEnd2)
        {
            ValidateDateSegment(dtStart1, dtEnd1);
            ValidateDateSegment(dtStart2, dtEnd2);

            DateTime dtMaxStart = dtStart1;
            if (dtStart2 > dtMaxStart)
            {
                dtMaxStart = dtStart2;
            }

            DateTime dtMinEnd = dtEnd1;
            if (dtEnd2 < dtMinEnd)
            {
                dtMinEnd = dtEnd2;
            }

            if (dtMaxStart > dtMinEnd)
            {
                return 0;
            }

            TimeSpan tsDiff = dtMinEnd - dtMaxStart;
            int iDays = tsDiff.Days + 1;

            if (iDays > MaxDaysLimit)
            {
                string strError = string.Format(
                    "Длина пересечения N = {0} превышает допустимое ограничение ({1} дней).",
                    iDays,
                    MaxDaysLimit
                );
                throw new CalculationException(strError);
            }

            return iDays;
        }

        // Рекурсивный метод расчёта произведения цифр числа N
        public int CalcDigitProduct(int iNumber)
        {
            if (iNumber < 0)
            {
                throw new CalculationException("Число N не может быть отрицательным.");
            }

            if (iNumber < 10)
            {
                return iNumber;
            }

            int iLastDigit = iNumber % 10;
            int iRestProduct = CalcDigitProduct(iNumber / 10);
            int iResult = iLastDigit * iRestProduct;
            return iResult;
        }
    }
}
