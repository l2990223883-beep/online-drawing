import torch
import torch.nn as nn
import torch.optim as optim
import numpy as np
import math


# 核心网络架构 (保持不变，支持 5 个类别)
class SELayer1D(nn.Module):
    def __init__(self, channel, reduction=4):
        super(SELayer1D, self).__init__()
        self.avg_pool = nn.AdaptiveAvgPool1d(1)
        self.fc = nn.Sequential(
            nn.Linear(channel, channel // reduction, bias=False),
            nn.ReLU(inplace=True),
            nn.Linear(channel // reduction, channel, bias=False),
            nn.Sigmoid()
        )

    def forward(self, x):
        b, c, _ = x.size()
        y = self.avg_pool(x).view(b, c)
        y = self.fc(y).view(b, c, 1)
        return x * y.expand_as(x)


class AutoDrawNet(nn.Module):
    def __init__(self, num_classes=5):  # 修改为 5 类
        super(AutoDrawNet, self).__init__()
        self.features = nn.Sequential(
            nn.Conv1d(2, 16, kernel_size=3, padding=1), nn.BatchNorm1d(16), nn.ReLU(), nn.MaxPool1d(2),
            nn.Conv1d(16, 32, kernel_size=3, padding=1), nn.BatchNorm1d(32), nn.ReLU(), SELayer1D(32), nn.MaxPool1d(2),
            nn.Conv1d(32, 64, kernel_size=3, padding=1), nn.BatchNorm1d(64), nn.ReLU(), nn.AdaptiveAvgPool1d(1)
        )
        self.classifier = nn.Sequential(nn.Linear(64, 32), nn.ReLU(), nn.Dropout(0.5), nn.Linear(32, num_classes))

    def forward(self, x):
        x = self.features(x).view(x.size(0), -1)
        return self.classifier(x)


def generate_synthetic_data(num_samples=5000, seq_len=64):
    X = np.zeros((num_samples, 2, seq_len), dtype=np.float32)
    y = np.zeros((num_samples,), dtype=np.int64)
    for i in range(num_samples):
        label = i % 5  # 0:直线, 1:矩形, 2:圆形, 3:三角形, 4:涂鸦
        y[i] = label
        t = np.linspace(0, 1, seq_len)
        noise = np.random.normal(0, 0.04, (2, seq_len))
        if label == 0:  # 直线
            X[i, 0, :], X[i, 1, :] = t * 2 - 1, (t * 2 - 1) * np.random.uniform(-1, 1)
        elif label == 1:  # 矩形 (闭合路径)
            pts = np.interp(t, [0, 0.25, 0.5, 0.75, 1], [-1, 1, 1, -1, -1]), np.interp(t, [0, 0.25, 0.5, 0.75, 1],
                                                                                       [-1, -1, 1, 1, -1])
            X[i, 0, :], X[i, 1, :] = pts[0], pts[1]
        elif label == 2:  # 圆形
            X[i, 0, :], X[i, 1, :] = np.cos(t * 2 * math.pi), np.sin(t * 2 * math.pi)
        elif label == 3:  # 三角形 (三点闭合)
            pts = np.interp(t, [0, 0.33, 0.66, 1], [-1, 1, 0, -1]), np.interp(t, [0, 0.33, 0.66, 1], [-1, -1, 1, -1])
            X[i, 0, :], X[i, 1, :] = pts[0], pts[1]
        elif label == 4:  # 涂鸦
            X[i, 0, :], X[i, 1, :] = np.cumsum(np.random.normal(0, 0.2, seq_len)), np.cumsum(
                np.random.normal(0, 0.2, seq_len))

        # 归一化并叠加上随机噪点
        for c in range(2):
            X[i, c, :] = 2 * (X[i, c, :] - X[i, c, :].min()) / (X[i, c, :].max() - X[i, c, :].min() + 1e-6) - 1 + noise[
                c]
    return torch.tensor(X), torch.tensor(y)


if __name__ == "__main__":
    X_train, y_train = generate_synthetic_data(10000)
    model = AutoDrawNet(num_classes=5)
    optimizer = optim.Adam(model.parameters(), lr=0.005)
    criterion = nn.CrossEntropyLoss()

    for epoch in range(15):
        outputs = model(X_train)
        loss = criterion(outputs, y_train)
        optimizer.zero_grad();
        loss.backward();
        optimizer.step()
        print(f"Epoch {epoch + 1} Loss: {loss.item():.4f}")

    # 强制单文件导出 (移除 dynamic_axes 往往能解决分卷问题)
    model.eval()
    torch.onnx.export(model, torch.randn(1, 2, 64), "AutoDraw.onnx", input_names=['input'], output_names=['output'],
                      opset_version=12)
    print("模型已成功导出为 AutoDraw.onnx")