using System;

namespace NfiCodeAssignment.Models
{
    public class Rectangle
    {
        public int Left { get; }
        public int Right { get; }
        public int Top { get; }
        public int Bottom { get; }

        public Rectangle(int x1, int y1, int x2, int y2)
        {
            Left = Math.Min(x1, x2);
            Right = Math.Max(x1, x2);
            Top = Math.Max(y1, y2);
            Bottom = Math.Min(y1, y2);
        }
    }
}
