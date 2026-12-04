using System;
using System.Text.RegularExpressions;

namespace Task5_OOP
{
    // Отдельный класс для проверки строк с генерацией ValidationException
    public class StringValidator
    {
        public string NormalizeString(string strText)
        {
            string strResult = strText.Trim();
            strResult = strResult.ToLower();

            while (strResult.Contains("  "))
            {
                strResult = strResult.Replace("  ", " ");
            }

            return strResult;
        }

        public void ValidateExactMatch(string strFirst, string strSecond)
        {
            if (strFirst != strSecond)
            {
                throw new ValidationException("Строки не совпадают посимвольно.");
            }
        }

        public void ValidateNormalizedMatch(string strFirst, string strSecond)
        {
            string strNormFirst = NormalizeString(strFirst);
            string strNormSecond = NormalizeString(strSecond);

            if (strNormFirst != strNormSecond)
            {
                throw new ValidationException("Строки не совпадают даже после приведения регистра и удаления лишних пробелов.");
            }
        }

        public void ValidateReverseMatch(string strFirst, string strSecond)
        {
            char[] arrChars = strSecond.ToCharArray();
            Array.Reverse(arrChars);
            string strReversed = new string(arrChars);

            if (strFirst != strReversed)
            {
                throw new ValidationException("Первая строка не является перевёртышем второй строки.");
            }
        }

        public void ValidateEmail(string strText)
        {
            string strPattern = @"^[a-zA-Z0-9._-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            bool bIsMatch = Regex.IsMatch(strText, strPattern);

            if (!bIsMatch)
            {
                throw new ValidationException("Строка не является email-адресом.");
            }
        }

        public void ValidatePhoneNumber(string strText)
        {
            string strPattern = @"^(\+7|8)[\s\-]?\(?[0-9]{3}\)?[\s\-]?[0-9]{3}[\s\-]?[0-9]{2}[\s\-]?[0-9]{2}$";
            bool bIsMatch = Regex.IsMatch(strText, strPattern);

            if (!bIsMatch)
            {
                throw new ValidationException("Строка не является телефонным номером.");
            }
        }

        public void ValidateIpAddress(string strText)
        {
            string strPattern = @"^((25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$";
            bool bIsMatch = Regex.IsMatch(strText, strPattern);

            if (!bIsMatch)
            {
                throw new ValidationException("Строка не является IPv4-адресом.");
            }
        }
    }
}
