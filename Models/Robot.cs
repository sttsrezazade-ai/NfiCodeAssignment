namespace NfiCodeAssignment.Models
{
    public class Robot
    {
        public string Id { get; }
        public int OriginX { get; }
        public int OriginY { get; }

        public Robot(string id, int originX, int originY)
        {
            Id = id;
            OriginX = originX;
            OriginY = originY;
        }
    }
}
