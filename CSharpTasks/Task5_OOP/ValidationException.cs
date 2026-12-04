using System;

namespace Task5_OOP
{
    // Собственный класс исключения для ошибок проверки (валидации) строк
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
