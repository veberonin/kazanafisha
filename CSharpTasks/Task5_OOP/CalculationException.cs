using System;

namespace Task5_OOP
{
    // Собственный класс исключения для математических ошибок и ошибок диапазонов дат
    public class CalculationException : Exception
    {
        private string strMessage;

        public CalculationException(string strMessage) : base(strMessage)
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
