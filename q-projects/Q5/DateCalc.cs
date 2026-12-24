using System;

namespace Q5
{
    // ==============================================================
    // УТИЛИТНЫЙ КЛАСС ДЛЯ ДАТ: валидация отрезка и длина
    // пересечения. Утилитный: не использует другие классы
    // приложения, кроме исключений (п.4 задания 5).
    // ==============================================================
    internal static class DateCalc
    {
        // Оба конца отрезка должны быть корректны: конец >= начало.
        // Нет — бросаем исключение с готовым текстом ошибки (п.2)
        public static void ValidateRange(DateTime start, DateTime end)
        {
            if (end < start)
                throw new InvalidDateRangeException();
        }

        // ------------------------------------------------------
        // ДЛИНА ПЕРЕСЕЧЕНИЯ ОТРЕЗКОВ В ДНЯХ (п.1 задания 2).
        // Сначала проверяем оба отрезка, потом:
        //   overlapStart = позднее из двух начал,
        //   overlapEnd   = раньше из двух концов;
        //   +1 — потому что ОБА конца отрезка включаем.
        // Пример: 12.12-17.12 и 10.12-15.12
        //         -> 12, 13, 14, 15 декабря -> N = 4
        // ------------------------------------------------------
        public static int CalculateOverlapDays(DateTime start1, DateTime end1,
            DateTime start2, DateTime end2)
        {
            ValidateRange(start1, end1);
            ValidateRange(start2, end2);

            DateTime overlapStart = start1 > start2 ? start1 : start2;
            DateTime overlapEnd = end1 < end2 ? end1 : end2;

            if (overlapStart > overlapEnd)
                return 0;                       // отрезки не пересекаются

            return (overlapEnd - overlapStart).Days + 1;   // +1: оба конца
        }
    }
}
