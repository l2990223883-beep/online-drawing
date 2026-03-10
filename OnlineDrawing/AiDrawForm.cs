using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OnlineDrawing
{
    public partial class AiDrawForm : UIPage
    {
        // ================= 画板与渲染资源 =================
        private Bitmap mainBitmap;
        private Pen handPen = new Pen(Color.Black, 3); // 用户手绘的画笔
        private Pen aiPen = new Pen(Color.LimeGreen, 4); // AI 纠正后的完美画笔（用绿色区分）

        // ================= 状态追踪与轨迹收集 =================
        private bool isDrawing = false;
        private Point lastPoint = Point.Empty;
        private string currentStrokeId = "";

        // 核心：用于收集用户每一笔的完整轨迹，送给 AI 推理
        private List<Point> currentStrokePoints = new List<Point>();

        public AiDrawForm()
        {
            InitializeComponent();
        }

        private void AiDrawForm_Load(object sender, EventArgs e)
        {
            // 初始化内存画板
            mainBitmap = new Bitmap(paintPB.Width, paintPB.Height);
            using (Graphics graphics = Graphics.FromImage(mainBitmap))
            {
                graphics.Clear(Color.White);
                // 开启抗锯齿，让线条更平滑
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            }
            paintPB.Image = mainBitmap;
        }

        // ================= 鼠标画板核心事件 =================

        private void paintPB_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDrawing = true;
                lastPoint = e.Location;
                currentStrokeId = Guid.NewGuid().ToString();

                // 落笔时，清空上一笔的轨迹，记录起点
                currentStrokePoints.Clear();
                currentStrokePoints.Add(e.Location);
            }
        }

        private void paintPB_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrawing)
            {
                // 1. 记录轨迹点
                currentStrokePoints.Add(e.Location);

                // 2. 在屏幕上绘制手绘线条
                using (Graphics graphics = Graphics.FromImage(mainBitmap))
                {
                    graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    graphics.DrawLine(handPen, lastPoint, e.Location);
                }
                paintPB.Invalidate();

                // 3. 局域网广播 (实时同步给其他人)
                DrawingInfo info = new DrawingInfo()
                {
                    StrokeId = currentStrokeId,
                    Type = 1,
                    StartPoint = lastPoint,
                    EndPoint = e.Location,
                    Color = handPen.Color,
                    BrushSize = (int)handPen.Width
                };

                // 触发服务端的绘画同步
                ServerCommand.Drawing(LoginForm.CurrentRoomPort, info);

                lastPoint = e.Location;
            }
        }

        private void paintPB_MouseUp(object sender, MouseEventArgs e)
        {
            if (isDrawing)
            {
                isDrawing = false;
                lastPoint = Point.Empty;

                // =========================================================
                // 抬笔瞬间：触发 AutoDraw 深度学习智能纠正！
                // =========================================================
                if (currentStrokePoints.Count > 10) // 过滤掉无意义的鼠标误触点
                {
                    // 克隆一份数据，丢入后台线程处理，绝不阻塞 UI 渲染
                    var strokeToAnalyze = new List<Point>(currentStrokePoints);
                    Task.Run(() => ProcessAutoDraw(strokeToAnalyze));
                }
            }

            if (currentStrokePoints.Count > 10)
            {
                // ====== 加这一行看看原始抓了多少个点 ======
                Console.WriteLine($"[诊断] 原始手绘点数：{currentStrokePoints.Count} 个");

                var strokeToAnalyze = new List<Point>(currentStrokePoints);
                Task.Run(() => ProcessAutoDraw(strokeToAnalyze));
            }
        }

        // ================= AI 深度学习推理核心 =================

        private void ProcessAutoDraw(List<Point> strokePoints)
        {
            try
            {
                float[] tensorData = AutoDrawProcessor.PreprocessStroke(strokePoints, 64);
                string modelPath = "AutoDraw.onnx";

                if (!File.Exists(modelPath))
                {
                    Console.WriteLine("[AutoDraw] 错误：找不到模型文件！请确保 AutoDraw.onnx 在 bin/Debug 目录下。");
                    return;
                }

                var inputTensor = new DenseTensor<float>(tensorData, new[] { 1, 2, 64 });
                var inputs = new List<NamedOnnxValue> { NamedOnnxValue.CreateFromTensor("input", inputTensor) };

                using (var session = new InferenceSession(modelPath))
                {
                    using (var results = session.Run(inputs))
                    {
                        var output = results.First().AsEnumerable<float>().ToArray();
                        int predictedClass = GetMaxConfidenceClass(output, out float confidence);

                        // --- 调试信息：请在 Visual Studio 的“输出”窗口查看 ---
                        Console.WriteLine($"[AutoDraw] 识别结果: 类别={predictedClass}, 置信度={confidence:P2}");

                        // 将阈值暂时调低到 0.5f，方便测试模型是否工作
                        if (confidence > 0.5f && predictedClass != 4)
                        {
                            this.Invoke((MethodInvoker)delegate
                            {
                                Rectangle boundingBox = GetBoundingBox(strokePoints);
                                ReplaceWithPerfectShape(predictedClass, boundingBox);
                            });
                        }
                        else if (predictedClass == 4)
                        {
                            Console.WriteLine("[AutoDraw] 判定为‘涂鸦’，不进行纠正。");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // 捕获所有可能的异常并打印
                Console.WriteLine($"[AutoDraw] 推理崩溃: {ex.Message}");
            }
        }

        // ================= 几何图形拟合与渲染 =================

        private void ReplaceWithPerfectShape(int shapeType, Rectangle bounds)
        {
            // 增加一个边距保护，防止图形贴边
            bounds.Inflate(2, 2);

            using (Graphics graphics = Graphics.FromImage(mainBitmap))
            {
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // 【关键改动】如果你想实现“替换”而不是“叠加”：
                // 在正式演示时，这里可以调用重绘背景的逻辑，但最简单的办法是直接画绿线
                // 为了让你看清效果，我们先把画笔加粗
                aiPen.Width = 6;

                switch (shapeType)
                {
                    case 0: // 直线
                        graphics.DrawLine(aiPen, bounds.Left, bounds.Top, bounds.Right, bounds.Bottom);
                        break;
                    case 1: // 矩形
                        graphics.DrawRectangle(aiPen, bounds);
                        break;
                    case 2: // 圆形
                        graphics.DrawEllipse(aiPen, bounds);
                        break;
                    case 3: // 三角形
                        Point[] trianglePoints = {
                    new Point(bounds.Left + bounds.Width / 2, bounds.Top),
                    new Point(bounds.Left, bounds.Bottom),
                    new Point(bounds.Right, bounds.Bottom)
                };
                        graphics.DrawPolygon(aiPen, trianglePoints);
                        break;
                }
            }

            // 强制刷新 UI
            paintPB.Refresh();
            Console.WriteLine($"[AutoDraw] 已成功绘制完美图形: 类型 {shapeType}");
        }

        // ================= 辅助工具方法 =================

        private int GetMaxConfidenceClass(float[] logits, out float maxConfidence)
        {
            // 简单的 Softmax 实现，将模型输出转为 0~1 的概率
            float maxLogit = logits.Max();
            float sum = logits.Sum(l => (float)Math.Exp(l - maxLogit));

            float[] probabilities = logits.Select(l => (float)Math.Exp(l - maxLogit) / sum).ToArray();

            maxConfidence = probabilities.Max();
            return Array.IndexOf(probabilities, maxConfidence);
        }

        private Rectangle GetBoundingBox(List<Point> points)
        {
            // 计算点集的最小外接矩形
            int minX = points.Min(p => p.X);
            int maxX = points.Max(p => p.X);
            int minY = points.Min(p => p.Y);
            int maxY = points.Max(p => p.Y);
            return new Rectangle(minX, minY, maxX - minX, maxY - minY);
        }
    }
}