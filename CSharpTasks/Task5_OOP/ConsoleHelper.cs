using System;
using System.Globalization;

namespace Task5_OOP
{
    // Вспомогательный статический класс для ввода и вывода в консоль.
    // Не ссылается на другие классы приложения и не содержит бизнес-логики расчётов.
    public static class ConsoleHelper
    {
        public static void PrintLine(string strMessage)
        {
            Console.WriteLine(strMessage);
        }

        public static void PrintEmptyLine()
        {
            Console.WriteLine();
        }

        public static void PrintError(string strError)
        {
            Console.WriteLine("Ошибка: " + strError);
        }

        public static int ReadInt(string strPrompt)
        {
            while (true)
            {
                Console.Write(strPrompt);
                string strInput = Console.ReadLine();
                int iValue;

                if (int.TryParse(strInput, out iValue))
                {
                    return iValue;
                }

                Console.WriteLine("Ошибка: введено недопустимое значение! Введите целое число.");
            }
        }

        public static DateTime ReadDate(string strPrompt)
        {
            while (true)
            {
                Console.Write(strPrompt);
                string strInput = Console.ReadLine();
                DateTime dtValue;

                bool bParsed = DateTime.TryParseExact(
                    strInput,
                    "dd.MM.yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out dtValue
                );

                if (bParsed)
                {
                    return dtValue;
                }

                Console.WriteLine("Ошибка: неверный формат даты! Введите дату в формате ДД.ММ.ГГГГ (например, 12.12.2020).");
            }
        }

        public static string ReadNonEmptyString(string strPrompt)
        {
            while (true)
            {
                Console.Write(strPrompt);
                string strInput = Console.ReadLine();

                if (strInput != null && strInput.Length > 0)
                {
                    return strInput;
                }

                Console.WriteLine("Ошибка: строка не может быть пустой! Повторите ввод.");
            }
        }
    }
}
