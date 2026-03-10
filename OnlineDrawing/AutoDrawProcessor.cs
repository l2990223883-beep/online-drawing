using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace OnlineDrawing
{
    /// <summary>
    /// AutoDraw 智能纠正预处理模块
    /// </summary>
    public class AutoDrawProcessor
    {
        /// <summary>
        /// 将用户的原始手绘轨迹，转化为模型标准的 1D Tensor 数组
        /// </summary>
        /// <param name="rawPoints">原始手绘坐标序列</param>
        /// <param name="targetCount">目标重采样点数（如 64）</param>
        /// <returns>长度为 targetCount * 2 的 float 数组 [x1, y1, x2, y2...]</returns>
        /// <summary>
        /// 将用户的原始手绘轨迹，转化为 PyTorch 标准的 Channels-First (Planar) 张量数组
        /// </summary>
        public static float[] PreprocessStroke(List<Point> rawPoints, int targetCount = 64)
        {
            if (rawPoints == null || rawPoints.Count < 2)
                return new float[targetCount * 2];

            // 1. 空间等距重采样 (保持不变)
            List<PointF> resampledPoints = Resample(rawPoints, targetCount);

            // 2. 严格对齐 Python 的 Min-Max 独立通道归一化
            List<PointF> normalizedPoints = Normalize(resampledPoints);

            // 3. 【核心修复】改为 PyTorch 要求的 Planar (通道分离) 内存排布！
            float[] tensorData = new float[targetCount * 2];
            for (int i = 0; i < targetCount; i++)
            {
                // 前 64 个坑位放 X 坐标 (Channel 0)
                tensorData[i] = normalizedPoints[i].X;

                // 后 64 个坑位放 Y 坐标 (Channel 1)
                tensorData[targetCount + i] = normalizedPoints[i].Y;
            }

            return tensorData;
        }

        /// <summary>
        /// 严格对齐 Python 训练时的独立通道缩放算法
        /// </summary>
        private static List<PointF> Normalize(List<PointF> points)
        {
            float minX = points.Min(p => p.X);
            float maxX = points.Max(p => p.X);
            float minY = points.Min(p => p.Y);
            float maxY = points.Max(p => p.Y);

            // 防止除零，给一个极小值 eps
            float rangeX = (maxX - minX) == 0 ? 1e-6f : (maxX - minX);
            float rangeY = (maxY - minY) == 0 ? 1e-6f : (maxY - minY);

            List<PointF> normalized = new List<PointF>();
            foreach (var p in points)
            {
                // 严格按照 Python 的公式：2 * (x - min) / (max - min) - 1
                float nx = 2 * (p.X - minX) / rangeX - 1.0f;
                float ny = 2 * (p.Y - minY) / rangeY - 1.0f;
                normalized.Add(new PointF(nx, ny));
            }

            return normalized;
        }

        /// <summary>
        /// 空间等距重采样算法
        /// </summary>
        private static List<PointF> Resample(List<Point> points, int n)
        {
            // 计算整条轨迹的物理总长度
            float totalLength = 0;
            for (int i = 1; i < points.Count; i++)
            {
                totalLength += Distance(points[i - 1], points[i]);
            }

            // 计算重采样步长 (Step Size)
            float stepLength = totalLength / (n - 1);
            float currentDistance = 0;

            List<PointF> resampled = new List<PointF> { new PointF(points[0].X, points[0].Y) };

            // 拷贝一份用于遍历，因为我们会动态插入点
            List<PointF> srcPoints = points.Select(p => new PointF(p.X, p.Y)).ToList();

            for (int i = 1; i < srcPoints.Count; i++)
            {
                PointF p1 = srcPoints[i - 1];
                PointF p2 = srcPoints[i];
                float d = Distance(p1, p2);

                if (currentDistance + d >= stepLength)
                {
                    // 线性插值计算出新点的位置
                    float qx = p1.X + ((stepLength - currentDistance) / d) * (p2.X - p1.X);
                    float qy = p1.Y + ((stepLength - currentDistance) / d) * (p2.Y - p1.Y);
                    PointF q = new PointF(qx, qy);

                    resampled.Add(q);
                    srcPoints.Insert(i, q); // 将新点插回原序列，以便继续计算
                    currentDistance = 0;
                }
                else
                {
                    currentDistance += d;
                }
            }

            // 兜底补齐：由于浮点数精度误差，可能最后差一两个点，直接用终点补齐
            while (resampled.Count < n)
            {
                resampled.Add(srcPoints.Last());
            }

            return resampled;
        }

        /// <summary>
        /// 尺度归一化算法
        /// </summary>


        private static float Distance(PointF p1, PointF p2)
        {
            float dx = p2.X - p1.X;
            float dy = p2.Y - p1.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }
    }
}