using System;

namespace WeatherApplication.Services
{
    public class EmailNotConfirmedException : Exception
    {
        public string ErrorCode { get; }

        public EmailNotConfirmedException(string message, string errorCode) : base(message)
        {
            ErrorCode = errorCode;
        }

        public EmailNotConfirmedException(string message, string errorCode, Exception innerException) : base(message, innerException)
        {
            ErrorCode = errorCode;
        }
    }
}
