using System;

namespace NfiCodeAssignment.Services
{
    public class InvalidScheduleFormatException : Exception
    {
        public InvalidScheduleFormatException()
        {
        }

        public InvalidScheduleFormatException(string message)
            : base(message)
        {
        }

        public InvalidScheduleFormatException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
