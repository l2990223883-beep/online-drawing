using Microsoft.AspNetCore.SignalR.Client;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace OnlineDrawing
{
    public partial class PaintForm : UIPage
    {
        static PaintForm paintForm;
        Bitmap mainBitmap;
        Pen pen = new Pen(Color.Red, 2);

        // 【重大升级】：将单步命令升级为“笔画组(Stroke)”
        // 外层List代表每一次撤回的“一笔”，内层List代表这一笔包含的“指令动作”
        private List<List<DrawingInfo>> commandHistory = new List<List<DrawingInfo>>();
        private Stack<List<DrawingInfo>> redoStack = new Stack<List<DrawingInfo>>();

        // 用于记录当前鼠标按下到抬起过程中的临时笔画
        private List<DrawingInfo> currentStroke = new List<DrawingInfo>();

        DrawingInfo info;
        private static HubConnection connection;

        public PaintForm()
        {
            InitializeComponent();
            paintForm = this;
        }

        private async void PaintForm_Load(object sender, EventArgs e)
        {
            mainBitmap = new Bitmap(paintPB.Width, paintPB.Height);
            pen = new Pen(Color.Red, 2);
            using (Graphics graphics = Graphics.FromImage(mainBitmap))
            {
                graphics.Clear(Color.White);
            }
            paintPB.Image = mainBitmap;
            info = new DrawingInfo() { Type = 1 };

            try
            {
                connection = await ServerCommand.ServerConn();
                ServerCommand.JoinRoom(LoginForm.CurrentRoomPort);
                ServerListen();
            }
            catch (Exception ex)
            {
                this.ShowWarningTip("无法连接到绘图服务器: " + ex.Message);
            }
        }

        private void paintPB_MouseDown(object sender, MouseEventArgs e)
        {
            info.IsDrawing = true;
            info.StartPoint = e.Location;
            // 【新增】每次落笔，初始化一个新的笔画组
            currentStroke = new List<DrawingInfo>();
        }

        private void paintPB_MouseMove(object sender, MouseEventArgs e)
        {
            if (info.IsDrawing)
            {
                switch (info.Type)
                {
                    case 1:
                        PaintLine(e); break;
                    case 2:
                        info.EndPoint = e.Location;
                        paintPB.Invalidate();
                        break;
                    case 3:
                        info.EndPoint = e.Location;
                        paintPB.Invalidate();
                        break;
                }
            }
        }

        private void paintPB_MouseUp(object sender, MouseEventArgs e)
        {
            info.IsDrawing = false;

            switch (info.Type)
            {
                case 1:
                    // 【新增】画线结束，将连续的线段作为一个整体笔画存入历史
                    if (currentStroke.Count > 0)
                    {
                        commandHistory.Add(currentStroke);
                        redoStack.Clear();
                    }
                    break;
                case 2:
                    PaintRectangle(e);
                    SaveCommandToHistory();
                    break;
                case 3:
                    PaintCircle(e);
                    SaveCommandToHistory();
                    break;
            }
        }

        private void SaveCommandToHistory()
        {
            DrawingInfo savedCommand = new DrawingInfo()
            {
                Type = info.Type,
                StartPoint = info.StartPoint,
                EndPoint = info.EndPoint,
                Color = pen.Color,
                BrushSize = (int)pen.Width
            };
            currentStroke.Add(savedCommand);
            commandHistory.Add(currentStroke); // 把这个图形作为一笔存入
            redoStack.Clear();
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PNG 图片|*.png|JPEG 图片|*.jpg|所有文件|*.*";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    mainBitmap.Save(sfd.FileName);
                    this.ShowSuccessTip("保存成功！");
                }
            }
        }

        private void LocalClear()
        {
            using (Graphics graphics = Graphics.FromImage(mainBitmap))
            {
                graphics.Clear(Color.White);
            }
            paintPB.Image = mainBitmap;
            paintPB.Invalidate(); // 【修复】必须调用 Invalidate 更新 UI

            commandHistory.Clear();
            redoStack.Clear();
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            LocalClear();
            ServerCommand.SendClear(LoginForm.CurrentRoomPort);
        }

        private void paintPB_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawImage(mainBitmap, Point.Empty);

            if (info.IsDrawing)
            {
                switch (info.Type)
                {
                    case 2:
                        e.Graphics.DrawRectangle(pen, GetRectangle(info.StartPoint, info.EndPoint)); break;
                    case 3:
                        e.Graphics.DrawEllipse(pen, GetRectangle(info.StartPoint, info.EndPoint)); break;
                }
            }
        }

        private void linesBtn_Click(object sender, EventArgs e) { info.Type = 1; }
        private void rectanglesBtn_Click(object sender, EventArgs e) { info.Type = 2; }
        private void circleBtn_Click(object sender, EventArgs e) { info.Type = 3; }
        private void triangleBtn_Click(object sender, EventArgs e) { info.Type = 4; }

        private void RedrawCanvas()
        {
            using (Graphics graphics = Graphics.FromImage(mainBitmap))
            {
                graphics.Clear(Color.White);

                // 双层遍历：按笔画顺序重绘，每笔内部按点重绘
                foreach (var stroke in commandHistory)
                {
                    foreach (var cmd in stroke)
                    {
                        Pen cmdPen = new Pen(cmd.Color == Color.Empty ? Color.Red : cmd.Color, cmd.BrushSize == 0 ? 2 : cmd.BrushSize);
                        switch (cmd.Type)
                        {
                            case 1:
                                graphics.DrawLine(cmdPen, cmd.StartPoint, cmd.EndPoint); break;
                            case 2:
                                graphics.DrawRectangle(cmdPen, GetRectangle(cmd.StartPoint, cmd.EndPoint)); break;
                            case 3:
                                graphics.DrawEllipse(cmdPen, GetRectangle(cmd.StartPoint, cmd.EndPoint)); break;
                        }
                        cmdPen.Dispose();
                    }
                }
            }
            paintPB.Image = mainBitmap;
            paintPB.Invalidate(); // 【核心修复】必须通知 PictureBox 强制刷新脏矩形区域
        }

        private void LocalUndo()
        {
            if (commandHistory.Count > 0)
            {
                var lastStroke = commandHistory[commandHistory.Count - 1];
                commandHistory.RemoveAt(commandHistory.Count - 1);
                redoStack.Push(lastStroke);
                RedrawCanvas();
            }
        }

        private void undoBtn_Click(object sender, EventArgs e)
        {
            if (commandHistory.Count > 0)
            {
                LocalUndo();
                ServerCommand.SendUndo(LoginForm.CurrentRoomPort);
            }
        }

        private void PaintLine(MouseEventArgs e)
        {
            using (Graphics graphics = Graphics.FromImage(mainBitmap))
            {
                if (info.IsDrawing)
                {
                    info.EndPoint = new Point(e.X, e.Y);
                    graphics.DrawLine(pen, info.StartPoint, info.EndPoint);
                    ServerCommand.Drawing(LoginForm.CurrentRoomPort, info);

                    DrawingInfo segment = new DrawingInfo()
                    {
                        Type = 1,
                        StartPoint = info.StartPoint,
                        EndPoint = info.EndPoint,
                        Color = pen.Color,
                        BrushSize = (int)pen.Width
                    };
                    currentStroke.Add(segment); // 把这一小段线段加入当前笔画组

                    info.StartPoint = info.EndPoint;
                    paintPB.Image = mainBitmap;
                    paintPB.Invalidate(); // 【修复】画线时实时刷新 UI
                }
            }
        }

        private void PaintRectangle(MouseEventArgs e)
        {
            using (Graphics graphics = Graphics.FromImage(mainBitmap))
            {
                info.EndPoint = e.Location;
                graphics.DrawRectangle(pen, GetRectangle(info.StartPoint, info.EndPoint));
                ServerCommand.Drawing(LoginForm.CurrentRoomPort, info);
            }
        }

        private Rectangle GetRectangle(Point startPoint, Point endPoint)
        {
            int x = Math.Min(startPoint.X, endPoint.X);
            int y = Math.Min(startPoint.Y, endPoint.Y);
            int width = Math.Abs(endPoint.X - startPoint.X);
            int height = Math.Abs(endPoint.Y - startPoint.Y);
            return new Rectangle(x, y, width, height);
        }

        private void PaintCircle(MouseEventArgs e)
        {
            using (Graphics graphics = Graphics.FromImage(mainBitmap))
            {
                info.EndPoint = e.Location;
                graphics.DrawEllipse(pen, GetRectangle(info.StartPoint, info.EndPoint));
                ServerCommand.Drawing(LoginForm.CurrentRoomPort, info);
            }
        }

        public void ServerListen()
        {
            connection.On<DrawingInfo>("ServerMessage", (incomingInfo) =>
            {
                Drawing(() =>
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        using (Graphics graphics = Graphics.FromImage(mainBitmap))
                        {
                            Pen remotePen = new Pen(incomingInfo.Color == Color.Empty ? Color.Red : incomingInfo.Color,
                                                    incomingInfo.BrushSize == 0 ? 2 : incomingInfo.BrushSize);

                            switch (incomingInfo.Type)
                            {
                                case 1:
                                    graphics.DrawLine(remotePen, incomingInfo.StartPoint, incomingInfo.EndPoint); break;
                                case 2:
                                    graphics.DrawRectangle(remotePen, GetRectangle(incomingInfo.StartPoint, incomingInfo.EndPoint)); break;
                                case 3:
                                    graphics.DrawEllipse(remotePen, GetRectangle(incomingInfo.StartPoint, incomingInfo.EndPoint)); break;
                            }
                            remotePen.Dispose();
                        }

                        // 将远端发来的动作封装为一个独立的笔画存入
                        commandHistory.Add(new List<DrawingInfo> { incomingInfo });

                        paintPB.Image = mainBitmap;
                        paintPB.Invalidate(); // 【修复】同步远端图像后更新 UI
                    });
                });
            });

            connection.On("ServerUndo", () =>
            {
                this.Invoke((MethodInvoker)delegate { LocalUndo(); });
            });

            connection.On("ServerClear", () =>
            {
                this.Invoke((MethodInvoker)delegate { LocalClear(); });
            }); 
        }

        public void Drawing(Action action) { action(); }
    }
}