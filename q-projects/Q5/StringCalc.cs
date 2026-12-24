using System.Text.RegularExpressions;

namespace Q5
{
    // ==============================================================
    // КЛАСС С «ВЫЧИСЛЕНИЯМИ» ПО СТРОКАМ (задание 5, «класс с
    // вычислениями»). Утилитный, ссылается только на исключения.
    //
    // ВАЖНОЕ ОТЛИЧИЕ ОТ Q3: проверки НЕ возвращают true/false,
    // а БРОСАЮТ исключение (как в Q4): несовпадение = ошибка
    // -> throw new StringValidationException("...")
    // ==============================================================
    internal static class StringCalc
    {
        // Точное сравнение: строки обязаны совпасть БУКВА в букву
        // (регистр и пробелы учитываются)
        public static void AreEqual(string str1, string str2)
        {
            if (str1 != str2)
                throw new StringValidationException("Strings do not match.");
        }

        // НОРМАЛИЗАЦИЯ строки (приведение к общему виду):
        //   ToLowerInvariant() — весь текст в нижний регистр;
        //   Trim()             — убрать пробелы по краям;
        //   Regex.Replace(@"\s+", " ") — один и более пробельных
        //                                  символов -> один пробел.
        // После этого "Привет  мир" и " привет мир " сравнятся как равные
        public static string NormalizeString(string str)
        {
            str = str.ToLowerInvariant();
            str = str.Trim();
            return Regex.Replace(str, @"\s+", " ");
        }

        // Сравнение ПОСЛЕ нормализации обеих строк
        public static void AreNormalizedEqual(string str1, string str2)
        {
            AreEqual(NormalizeString(str1), NormalizeString(str2));
        }

        // Проверка «перевёрнутой» строки: сначала длины обязаны
        // совпасть (иначе выход за границы), потом сверяем
        // str1[i] с str2[последний индекс - i]
        public static void AreReversed(string str1, string str2)
        {
            if (str1.Length != str2.Length)
                throw new StringValidationException("Strings have different lengths.");

            for (int i = 0; i < str1.Length; i++)
            {
                if (str1[i] != str2[str2.Length - 1 - i])
                {
                    throw new StringValidationException(
                        "Strings are not reversed versions of each other.");
                }
            }
        }

        // РЕГУЛЯРНЫЕ ВЫРАЖЕНИЯ (Regex): шаблоны строк.
        // Email вида имя@домен.ру; Regex.IsMatch -> true/false,
        // но мы при неудаче бросаем исключение
        public static void IsEmail(string str)
        {
            const string pattern =
                @"\A(?=.{1,254}\z)(?=[^@]{1,64}@)[a-zA-Z0-9][a-zA-Z0-9_%+-]*(?:\.[a-zA-Z0-9_%+-]+)*@(?:[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?\.)+[a-zA-Z]{2,63}\z";

            if (!Regex.IsMatch(str, pattern))
                throw new StringValidationException("Invalid email address!");
        }

        // Телефон вида +7 999 123 45 67 или 8(999)123-45-67:
        // \A\+?[78] — начало, опционально +7 или 8;
        // (?:\([0-9]{3}\)|[0-9]{3}) — код в скобках или без;
        // далее цифры с необязательными разделителями; \z — конец
        public static void IsPhoneNumber(string str)
        {
            const string pattern =
                @"\A\+?[78] ?(?:\([0-9]{3}\)|[0-9]{3}) ?[0-9]{3}[ -]?[0-9]{2}[ -]?[0-9]{2}\z";

            if (!Regex.IsMatch(str, pattern))
                throw new StringValidationException("Invalid phone number!");
        }

        // IPv4: ровно 4 «октета» 0..255 через точку (192.168.0.1).
        // octet — один октет: 250-255 | 200-249 | 100-199 | 0-99;
        // (\.{octet}){3} — ещё три октета после точки
        public static void IsIPAddress(string str)
        {
            const string octet = @"(25[0-5]|2[0-4][0-9]|1[0-9]{2}|[1-9]?[0-9])";
            string pattern = $@"\A{octet}(\.{octet}){{3}}\z";

            if (!Regex.IsMatch(str, pattern))
                throw new StringValidationException("Invalid IPv4 address!");
        }
    }
}
