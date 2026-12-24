using System;

namespace Q5
{
    // ==============================================================
    // ИЕРАРХИЯ СВОИХ КЛАССОВ ИСКЛЮЧЕНИЙ (требование 2 задания 5:
    // «определить собственные классы исключений с текстом ошибок»).
    //
    // НАСЛЕДОВАНИЕ (файл «Наследование.doc»): все ошибки
    // наследуются от общего родителя ValidationException, а тот —
    // от System.Exception. Благодаря этому Menu/пункты могут ловить
    // ЛЮБУЮ нашу ошибку одним catch (ValidationException ex).
    //
    //   Exception (из коробки)
    //     └── ValidationException (наш общий родитель)
    //           ├── NegativeSqrtException
    //           ├── InvalidDateRangeException
    //           ├── RecursionLimitException
    //           └── StringValidationException
    // ==============================================================

    // Общий родитель всех наших ошибок. Не sealed — от него
    // ещё будут наследоваться (в отличие от конкретных ошибок)
    internal class ValidationException : Exception
    {
        // Пробрасываем текст наверх в конструктор Exception
        public ValidationException(string message) : base(message) { }
    }

    // Ошибка пункта [2]: X + Y < 0 — корень из отрицательного числа
    internal sealed class NegativeSqrtException : ValidationException
    {
        public NegativeSqrtException()
            : base("X + Y cannot be negative. Try again!") { }
    }

    // Ошибка пункта [3]: конец отрезка раньше его начала
    internal sealed class InvalidDateRangeException : ValidationException
    {
        public InvalidDateRangeException()
            : base("End date cannot be earlier than start date. Try again!") { }
    }

    // Ошибка пункта [3]: аргумент рекурсии больше допустимого
    internal sealed class RecursionLimitException : ValidationException
    {
        public RecursionLimitException(long maxN)
            : base($"N cannot exceed {maxN}") { }
    }

    // Ошибки проверки строк (пункт [4], задание 4):
    // каждая неудачная проверка бросает своё сообщение
    internal sealed class StringValidationException : ValidationException
    {
        public StringValidationException(string message) : base(message) { }
    }
}
