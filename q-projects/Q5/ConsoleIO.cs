using System;
using System.Globalization;

namespace Q5
{
    // ==============================================================
    // УТИЛИТНЫЙ КЛАСС ВВОДА-ВЫВОДА (требование 1 задания 5:
    // «отделить методы для работы с вводом-выводом в отдельный
    // класс»). Сквозной функционал: им пользуются ВСЕ пункты меню.
    //
    // Здесь ТОЛЬКО чтение и печать — никаких расчётов (п.6).
    // Все методы static: объект для работы с вводом не нужен.
    // ==============================================================
    internal static class ConsoleIO
    {
        // Печать строки (пустая строка по умолчанию — как Console.WriteLine)
        public static void WriteLine(string text = "")
        {
            Console.WriteLine(text);
        }

        // Печать без перевода строки (нужно для произведения цифр)
        public static void Write(string text)
        {
            Console.Write(text);
        }

        // «Typesafe» чтение строки: если ввод оборван (Ctrl+Z, конец
        // файла) — Console.ReadLine() вернёт null. Мы не хотим крутиться
        // в цикле вечно, поэтому бросаем EndOfStreamException, который
        // ловит Program.Main и корректно завершает программу.
        private static string ReadLine()
        {
            return Console.ReadLine() ?? throw new EndOfStreamException();
        }

        // Чтение целого числа: int.TryParse — «проверка на дурака»:
        // не число -> сообщение и повторный запрос
        public static int ReadInt(string name)
        {
            while (true)
            {
                Write($"\nEnter {name}: ");

                if (int.TryParse(ReadLine(), out int val))
                {
                    return val;
                }

                WriteLine("Enter a valid integer. Try again!\n");
            }
        }

        // Чтение даты строго в формате ДД.ММ.ГГГГ (п.5 задания 2):
        // TryParseExact не пропустит "12/12/2020" и "31.02.2020"
        public static DateTime ReadDate(string name)
        {
            while (true)
            {
                Write($"Enter {name} (DD.MM.YYYY): ");
                string input = ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    WriteLine("Date cannot be empty. Try again!");
                    continue;
                }

                if (DateTime.TryParseExact(input, "dd.MM.yyyy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None,
                    out DateTime date))
                {
                    return date;
                }

                WriteLine("Invalid date or format. Use DD.MM.YYYY. Try again!");
            }
        }

        // Чтение непустой строки (пустую не принимаем)
        public static string ReadString(string name)
        {
            while (true)
            {
                Write($"Enter {name}: ");
                string input = ReadLine();

                if (!string.IsNullOrEmpty(input))
                {
                    return input;
                }

                WriteLine("String cannot be empty. Try again!");
            }
        }
    }
}
