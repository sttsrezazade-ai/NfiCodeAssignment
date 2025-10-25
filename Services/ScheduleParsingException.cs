using System;

namespace NfiCodeAssignment.Services
{
    public class ScheduleParsingException : Exception
    {
        public ScheduleParsingException()
        {
        }

        public ScheduleParsingException(string message)
            : base(message)
        {
        }

        public ScheduleParsingException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
