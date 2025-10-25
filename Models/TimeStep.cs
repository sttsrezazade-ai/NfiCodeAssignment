namespace NfiCodeAssignment.Models
{
    public class TimeStep
    {
        public int Step { get; }
        public string RobotId { get; }
        public int PositionX { get; }
        public int PositionY { get; }

        public TimeStep(int step, string robotId, int positionX, int positionY)
        {
            Step = step;
            RobotId = robotId;
            PositionX = positionX;
            PositionY = positionY;
        }
    }
}
