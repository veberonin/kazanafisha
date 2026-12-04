using System;

namespace Task4_Exceptions
{
    // Собственный класс исключения для ошибок валидации строк
    public class ValidationException : Exception
    {
        private string strMessage;

        public ValidationException(string strMessage) : base(strMessage)
        {
            this.strMessage = strMessage;
        }

        public override string Message
        {
            get
            {
                return strMessage;
            }
        }
    }
}
