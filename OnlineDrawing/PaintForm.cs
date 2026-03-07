using Microsoft.AspNetCore.SignalR.Client;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OnlineDrawing
{
    public partial class PaintForm : UIPage
    {
        static PaintForm paintForm;
        Bitmap mainBitmap;
        Pen pen = new Pen(Color.Red, 2);
        private Stack<Bitmap> history = new Stack<Bitmap>();
        DrawingInfo info;
        private static HubConnection connection;

        public PaintForm()
        {
            InitializeComponent();
            paintForm = this;
        }

        private async void PaintForm_Load(object sender, EventArgs e)
        {
            //内存中的位图初始化
            mainBitmap = new Bitmap(paintPB.Width, paintPB.Height);
            //画笔初始化
            pen = new Pen(Color.Red, 2);
            //画板初始化
            using (Graphics graphics = Graphics.FromImage(mainBitmap))
            {
                graphics.Clear(Color.White);

            }
            paintPB.Image = mainBitmap;

            history.Push((Bitmap)mainBitmap.Clone());

            //各属性初始化
            info = new DrawingInfo() { Type = 1 };

            //监听
            connection = await ServerCommand.ServerConn();
            ServerListen();
        }

        private void paintPB_MouseDown(object sender, MouseEventArgs e)
        {
            info.IsDrawing = true;
            info.StartPoint = e.Location;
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
                        {
                            info.EndPoint = e.Location;
                            paintPB.Invalidate();
                        }
                        break;
                    case 3:
                        {
                            info.EndPoint = e.Location;
                            paintPB.Invalidate();
                        }
                        break;
                    default:
                        return;
                }
            }
        }

        private void paintPB_MouseUp(object sender, MouseEventArgs e)
        {
            info.IsDrawing = false;
            switch (info.Type)
            {
                case 1:
                    {
                        history.Push((Bitmap)mainBitmap.Clone());

                    }
                    break;
                case 2:
                    PaintRectangle(e); break;
                case 3:
                    PaintCircle(e); break;
                default:
                    return;
            }
        }

        //保存
        private void saveBtn_Click(object sender, EventArgs e)
        {
            mainBitmap.Save("D:\\桌面\\ImageFormat.png");
        }

        //清屏
        private void clearBtn_Click(object sender, EventArgs e)
        {
            using (Graphics graphics = Graphics.FromImage(mainBitmap))
            {
                graphics.Clear(Color.White);
                paintPB.Image = mainBitmap;
            }
        }

        private void paintPB_Paint(object sender, PaintEventArgs e)
        {
            //读取位图中的画面,覆盖在PaintTB上
            e.Graphics.DrawImage(mainBitmap, Point.Empty);

            //在PaintTB上绘画
            if (info.IsDrawing)
            {
                switch (info.Type)
                {
                    case 1:
                        break;
                    case 2:
                        e.Graphics.DrawRectangle(pen, GetRectangle(info.StartPoint, info.EndPoint)); break;
                    case 3:
                        e.Graphics.DrawEllipse(pen, GetCircle(info.StartPoint, info.EndPoint)); break;
                    default:
                        return;
                }
            }
        }

        private void linesBtn_Click(object sender, EventArgs e)
        {
            info.Type = 1;
        }

        private void rectanglesBtn_Click(object sender, EventArgs e)
        {
            info.Type = 2;
        }

        private void circleBtn_Click(object sender, EventArgs e)
        {
            info.Type = 3;
        }

        private void triangleBtn_Click(object sender, EventArgs e)
        {
            info.Type = 4;
        }

        //撤回
        private void undoBtn_Click(object sender, EventArgs e)
        {
            if (history.Count > 1)
            {
                // 移除当前状态并销毁
                Bitmap popped = history.Pop();
                popped.Dispose();

                // 恢复上一个状态
                mainBitmap = (Bitmap)history.Peek().Clone();
                paintPB.Image = mainBitmap;
            }
        }

        //画线
        private void PaintLine(MouseEventArgs e)
        {
            //绘图类对象初始化
            //先在位图上绘画，再贴图
            using (Graphics graphics = Graphics.FromImage(mainBitmap))
            {
                if (info.IsDrawing)
                {
                    info.EndPoint = new Point(e.X, e.Y);
                    graphics.DrawLine(pen, info.StartPoint, info.EndPoint);


                    ServerCommand.Drawing(info);
                    info.StartPoint = info.EndPoint;
                    paintPB.Image = mainBitmap;
                }

                if (info.IsDrawing)
                {
                    graphics.DrawLine(pen, info.StartPoint, info.EndPoint);
                }
            }
        }

        //画矩形
        private void PaintRectangle(MouseEventArgs e)
        {
            //在mainBitmap位图上绘画
            using (Graphics graphics = Graphics.FromImage(mainBitmap))
            {

                info.EndPoint = e.Location;
                graphics.DrawRectangle(pen, GetRectangle(info.StartPoint, info.EndPoint));
                history.Push((Bitmap)mainBitmap.Clone());
                ServerCommand.Drawing(info);
            }
        }

        //计算矩形正确位置
        private Rectangle GetRectangle(Point startPoint, Point endPoint)
        {
            int x = Math.Min(startPoint.X, endPoint.X);
            int y = Math.Min(startPoint.Y, endPoint.Y);
            int width = Math.Abs(endPoint.X - startPoint.X);
            int height = Math.Abs(endPoint.Y - startPoint.Y);

            return new Rectangle(x, y, width, height);
        }

        //画圆形
        private void PaintCircle(MouseEventArgs e)
        {
            using (Graphics graphics = Graphics.FromImage(mainBitmap))
            {
                info.EndPoint = e.Location;
                graphics.DrawEllipse(pen, GetRectangle(info.StartPoint, info.EndPoint));
                history.Push((Bitmap)mainBitmap.Clone());
                ServerCommand.Drawing(info);
            }
        }

        //计算圆正确位置
        private RectangleF GetCircle(Point startPoint, Point endPoint)
        {
            int fullWidth = endPoint.X - startPoint.X;
            int fullHeight = endPoint.Y - startPoint.Y;

            // 确定最小的维度以保持正圆
            float minDimension = Math.Min(fullWidth, fullHeight);

            // 计算中心点
            float centerX = startPoint.X + fullWidth / 2.0f;
            float centerY = startPoint.Y + fullHeight / 2.0f;

            // 创建一个宽高比例为 1:1 的矩形
            RectangleF circleRect = new RectangleF(
                centerX - minDimension / 2.0f,
                centerY - minDimension / 2.0f,
                minDimension,
                minDimension
            );

            return circleRect;

            //int x = Math.Min(startPoint.X, endPoint.X);
            //int y = Math.Min(startPoint.Y, endPoint.Y);
            //Point point = new Point(x, y);
            //double distance = Math.Sqrt(Math.Pow(endPoint.X - startPoint.X, 2) + Math.Pow(endPoint.Y - startPoint.Y, 2));
            ////RectangleF r = new RectangleF(x, y, (float)distance, (float)distance);
            //r = (int)distance;
            //return new RectangleF(x, y, (float)distance, (float)distance);

            return circleRect;
        }

        public void ServerListen()
        {
            connection.On<DrawingInfo>("ServerMessage", (DrawingInfo) =>
            {
                info = DrawingInfo;
                switch (info.Type)
                {
                    case 1:
                        {
                            Drawing(() =>
                            {
                                this.Invoke((MethodInvoker)delegate
                                {
                                    using (Graphics graphics = Graphics.FromImage(mainBitmap))
                                    {
                                        graphics.DrawLine(pen, info.StartPoint, info.EndPoint);
                                    }
                                    paintPB.Image = mainBitmap;
                                    
                                });
                            });
                        }; break;
                    case 2:
                        {
                            Drawing(() =>
                            {
                                this.Invoke((MethodInvoker)delegate
                                {
                                    using (Graphics graphics = Graphics.FromImage(mainBitmap))
                                    {
                                        graphics.DrawRectangle(pen, GetRectangle(info.StartPoint, info.EndPoint));
                                    }
                                    paintPB.Image = mainBitmap;
                                    history.Push((Bitmap)mainBitmap.Clone());
                                });
                            });
                        }; break;
                    case 3:
                        {
                            Drawing(() =>
                            {
                                this.Invoke((MethodInvoker)delegate
                                {
                                    using (Graphics graphics = Graphics.FromImage(mainBitmap))
                                    {
                                        graphics.DrawEllipse(pen, GetRectangle(info.StartPoint, info.EndPoint));
                                    }
                                    paintPB.Image = mainBitmap;
                                    history.Push((Bitmap)mainBitmap.Clone());
                                });
                            });
                        }; break;
                    default: return;
                }
                
            });

            
        }

        public void Drawing(Action action) { action(); }


    }
}
