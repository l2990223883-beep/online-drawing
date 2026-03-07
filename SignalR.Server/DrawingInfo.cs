using System.Drawing;

namespace SignalR.Server
{
    public class DrawingInfo
    {
        public Point StartPoint { get; set; }
        public Point EndPoint { get; set; }
        public Color Color { get; set; }
        public int BrushSize { get; set; }
        public bool IsDrawing { get; set; }
        public int Type { get; set; }
    }
}
