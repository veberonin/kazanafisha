using System;

namespace Task5_OOP
{
    // Класс пункта меню [4] Strings
    // Принимает две типизированные строки и выполняет проверки через StringValidator.
    public class StringsTask : MenuTask
    {
        private string strFirst;
        private string strSecond;

        public StringsTask(string strFirst, string strSecond) : base("Strings: Проверка двух строк")
        {
            this.strFirst = strFirst;
            this.strSecond = strSecond;
        }

        protected override void Execute()
        {
            StringValidator validator = new StringValidator();

            try
            {
                validator.ValidateExactMatch(strFirst, strSecond);
                ConsoleHelper.PrintLine("1. Посимвольное совпадение: УСПЕШНО (строки полностью совпадают)");
            }
            catch (ValidationException ex)
            {
                ConsoleHelper.PrintLine("1. Посимвольное совпадение: ОШИБКА — " + ex.Message);
            }

            try
            {
                validator.ValidateNormalizedMatch(strFirst, strSecond);
                ConsoleHelper.PrintLine("2. Совпадение после форматирования: УСПЕШНО");
            }
            catch (ValidationException ex)
            {
                ConsoleHelper.PrintLine("2. Совпадение после форматирования: ОШИБКА — " + ex.Message);
            }

            try
            {
                validator.ValidateReverseMatch(strFirst, strSecond);
                ConsoleHelper.PrintLine("3. Проверка на перевёртыш: УСПЕШНО (1-я строка — перевёртыш 2-й)");
            }
            catch (ValidationException ex)
            {
                ConsoleHelper.PrintLine("3. Проверка на перевёртыш: ОШИБКА — " + ex.Message);
            }

            ConsoleHelper.PrintLine("4. Проверка форматов (RegExp):");
            CheckFormatsForSingleString(validator, "Строка 1", strFirst);
            CheckFormatsForSingleString(validator, "Строка 2", strSecond);
        }

        private void CheckFormatsForSingleString(StringValidator validator, string strLabel, string strText)
        {
            ConsoleHelper.PrintLine("   " + strLabel + " (\"" + strText + "\"):");

            try
            {
                validator.ValidateEmail(strText);
                ConsoleHelper.PrintLine("     - Email: ДА (корректный email)");
            }
            catch (ValidationException ex)
            {
                ConsoleHelper.PrintLine("     - Email: НЕТ (" + ex.Message + ")");
            }

            try
            {
                validator.ValidatePhoneNumber(strText);
                ConsoleHelper.PrintLine("     - Телефон: ДА (корректный телефон)");
            }
            catch (ValidationException ex)
            {
                ConsoleHelper.PrintLine("     - Телефон: НЕТ (" + ex.Message + ")");
            }

            try
            {
                validator.ValidateIpAddress(strText);
                ConsoleHelper.PrintLine("     - IP-адрес: ДА (корректный IP-адрес)");
            }
            catch (ValidationException ex)
            {
                ConsoleHelper.PrintLine("     - IP-адрес: НЕТ (" + ex.Message + ")");
            }
        }
    }
}
