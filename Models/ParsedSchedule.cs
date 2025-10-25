using System.Collections.Generic;

namespace NfiCodeAssignment.Models
{
    public class ParsedSchedule
    {
        public List<Robot> Robots { get; } = new List<Robot>();
        public List<TimeStep> TimeSteps { get; } = new List<TimeStep>();
    }
}
