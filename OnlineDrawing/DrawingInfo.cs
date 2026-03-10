using System.Drawing;

namespace OnlineDrawing // 服务端那个命名空间是 SignalR.Server，注意区分
{
    public class DrawingInfo
    {
        public string StrokeId { get; set; } // 【核心新增】用于追踪属于同一笔画的所有坐标点
        public Point StartPoint { get; set; }
        public Point EndPoint { get; set; }
        public Color Color { get; set; }
        public int BrushSize { get; set; }
        public bool IsDrawing { get; set; }
        public int Type { get; set; }
    }
}