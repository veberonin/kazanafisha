namespace Q5
{
    // ==============================================================
    // ПУНКТ МЕНЮ [4]: сравнение двух строк и проверка их формата.
    //
    // Чтения нет (п.5): строки приходят готовыми параметрами.
    // Проверки — в StringCalc, а тут только вызов и ПЕЧАТЬ результата.
    //
    // Каждая проверка обёрнута в try / catch (задание 4):
    //   try   — «пытаемся проверить»;
    //   catch — проверка бросила исключение -> печатаем False
    //           и текст ошибки ex.Message. Программа не падает.
    // ==============================================================
    internal sealed class StringsTask : Task
    {
        public StringsTask() : base(4, "Strings")
        {
        }

        public void Execute(string str1, string str2)
        {
            ShowStringResults(str1, str2);
            ShowFormatResults("First string", str1);
            ShowFormatResults("Second string", str2);
        }

        // Три сравнения строк (точное / после нормализации / перевёрнутое)
        private static void ShowStringResults(string str1, string str2)
        {
            ConsoleIO.WriteLine("\nString comparison:");

            try
            {
                StringCalc.AreEqual(str1, str2);
                ConsoleIO.WriteLine("Exact match: True");
            }
            catch (ValidationException ex)
            {
                // Ловим НАШ тип исключения — это работает полиморфизм:
                // пойман и базовый ValidationException, и любой его наследник
                ConsoleIO.WriteLine($"Exact match: False. {ex.Message}");
            }

            try
            {
                StringCalc.AreNormalizedEqual(str1, str2);
                ConsoleIO.WriteLine("Normalized match: True");
            }
            catch (ValidationException ex)
            {
                ConsoleIO.WriteLine($"Normalized match: False. {ex.Message}");
            }

            try
            {
                StringCalc.AreReversed(str1, str2);
                ConsoleIO.WriteLine("Reverse match: True");
            }
            catch (ValidationException ex)
            {
                ConsoleIO.WriteLine($"Reverse match: False. {ex.Message}");
            }
        }

        // Три проверки формата: email, телефон, IPv4 — всё через Regex
        private static void ShowFormatResults(string name, string str)
        {
            ConsoleIO.WriteLine($"\n{name}: {str}");

            try
            {
                StringCalc.IsEmail(str);
                ConsoleIO.WriteLine("Email: True");
            }
            catch (ValidationException ex)
            {
                ConsoleIO.WriteLine($"Email: False. {ex.Message}");
            }

            try
            {
                StringCalc.IsPhoneNumber(str);
                ConsoleIO.WriteLine("Phone number: True");
            }
            catch (ValidationException ex)
            {
                ConsoleIO.WriteLine($"Phone number: False. {ex.Message}");
            }

            try
            {
                StringCalc.IsIPAddress(str);
                ConsoleIO.WriteLine("IP address: True");
            }
            catch (ValidationException ex)
            {
                ConsoleIO.WriteLine($"IP address: False. {ex.Message}");
            }

            ConsoleIO.WriteLine();
        }
    }
}
