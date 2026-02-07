using IntelligentAI.Core;

namespace IntelligentAI.Perception;

/// <summary>
/// 视觉输入 - 表示图像或视频输入
/// </summary>
public class VisualInput : ISensoryInput
{
    public SensoryType Type => SensoryType.Visual;
    public DateTime Timestamp { get; }
    public byte[] RawData { get; }
    
    /// <summary>
    /// 图像宽度
    /// </summary>
    public int Width { get; }
    
    /// <summary>
    /// 图像高度
    /// </summary>
    public int Height { get; }
    
    /// <summary>
    /// 颜色通道数
    /// </summary>
    public int Channels { get; }
    
    /// <summary>
    /// 预计算的特征向量
    /// </summary>
    private double[]? _cachedFeatureVector;
    
    public VisualInput(byte[] imageData, int width, int height, int channels = 3)
    {
        RawData = imageData ?? throw new ArgumentNullException(nameof(imageData));
        Width = width;
        Height = height;
        Channels = channels;
        Timestamp = DateTime.UtcNow;
    }
    
    /// <summary>
    /// 提取视觉特征向量
    /// </summary>
    public double[] GetFeatureVector()
    {
        if (_cachedFeatureVector != null)
        {
            return _cachedFeatureVector;
        }
        
        // 提取简单的视觉特征：
        // 1. 颜色直方图
        // 2. 纹理特征
        // 3. 形状特征
        
        var features = new List<double>();
        
        // 颜色直方图（简化版：计算RGB平均值和方差）
        features.AddRange(ExtractColorFeatures());
        
        // 纹理特征（简化版：计算像素变化）
        features.AddRange(ExtractTextureFeatures());
        
        // 边缘特征
        features.AddRange(ExtractEdgeFeatures());
        
        _cachedFeatureVector = features.ToArray();
        return _cachedFeatureVector;
    }
    
    /// <summary>
    /// 提取颜色特征
    /// </summary>
    private double[] ExtractColorFeatures()
    {
        var features = new double[Channels * 2]; // 均值和方差
        
        try
        {
            if (RawData.Length < Width * Height * Channels)
            {
                return features; // 返回零向量
            }
            
            for (int c = 0; c < Channels; c++)
            {
                double sum = 0;
                int count = 0;
                
                // 计算均值
                for (int i = c; i < RawData.Length; i += Channels)
                {
                    sum += RawData[i];
                    count++;
                }
                
                double mean = count > 0 ? sum / count : 0;
                features[c * 2] = mean / 255.0; // 归一化到[0,1]
                
                // 计算方差
                double varianceSum = 0;
                for (int i = c; i < RawData.Length; i += Channels)
                {
                    double diff = RawData[i] - mean;
                    varianceSum += diff * diff;
                }
                
                double variance = count > 0 ? varianceSum / count : 0;
                features[(c * 2) + 1] = Math.Sqrt(variance) / 255.0; // 标准差，归一化
            }
        }
        catch (Exception)
        {
            // 错误处理：返回零向量
            Array.Fill(features, 0.0);
        }
        
        return features;
    }
    
    /// <summary>
    /// 提取纹理特征（使用梯度统计）
    /// </summary>
    private double[] ExtractTextureFeatures()
    {
        var features = new double[4]; // 水平和垂直梯度的均值和方差
        
        try
        {
            if (Width <= 1 || Height <= 1 || RawData.Length < Width * Height * Channels)
            {
                return features;
            }
            
            var horizontalGradients = new List<double>();
            var verticalGradients = new List<double>();
            
            // 计算梯度（使用灰度值）
            for (int y = 0; y < Height - 1; y++)
            {
                for (int x = 0; x < Width - 1; x++)
                {
                    int idx = ((y * Width) + x) * Channels;
                    if (idx + Channels + (Width * Channels) < RawData.Length)
                    {
                        // 转换为灰度
                        double gray = GetGrayscale(idx);
                        double grayRight = GetGrayscale(idx + Channels);
                        double grayDown = GetGrayscale(idx + (Width * Channels));
                        
                        horizontalGradients.Add(Math.Abs(grayRight - gray));
                        verticalGradients.Add(Math.Abs(grayDown - gray));
                    }
                }
            }
            
            // 计算统计量
            if (horizontalGradients.Count > 0)
            {
                features[0] = horizontalGradients.Average() / 255.0;
                features[1] = CalculateStdDev(horizontalGradients) / 255.0;
            }
            
            if (verticalGradients.Count > 0)
            {
                features[2] = verticalGradients.Average() / 255.0;
                features[3] = CalculateStdDev(verticalGradients) / 255.0;
            }
        }
        catch (Exception)
        {
            Array.Fill(features, 0.0);
        }
        
        return features;
    }
    
    /// <summary>
    /// 提取边缘特征
    /// </summary>
    private double[] ExtractEdgeFeatures()
    {
        var features = new double[2]; // 边缘密度和方向
        
        try
        {
            if (Width <= 1 || Height <= 1 || RawData.Length < Width * Height * Channels)
            {
                return features;
            }
            
            int edgeCount = 0;
            double directionSum = 0;
            
            for (int y = 1; y < Height - 1; y++)
            {
                for (int x = 1; x < Width - 1; x++)
                {
                    int idx = ((y * Width) + x) * Channels;
                    if (idx + Channels + (Width * Channels) < RawData.Length)
                    {
                        double gx = GetGrayscale(idx + Channels) - GetGrayscale(idx - Channels);
                        double gy = GetGrayscale(idx + (Width * Channels)) - GetGrayscale(idx - (Width * Channels));
                        
                        double magnitude = Math.Sqrt((gx * gx) + (gy * gy));
                        
                        if (magnitude > 30) // 边缘阈值
                        {
                            edgeCount++;
                            directionSum += Math.Atan2(gy, gx);
                        }
                    }
                }
            }
            
            int totalPixels = (Width - 2) * (Height - 2);
            features[0] = totalPixels > 0 ? (double)edgeCount / totalPixels : 0;
            features[1] = edgeCount > 0 ? directionSum / edgeCount : 0;
        }
        catch (Exception)
        {
            Array.Fill(features, 0.0);
        }
        
        return features;
    }
    
    /// <summary>
    /// 获取灰度值
    /// </summary>
    private double GetGrayscale(int startIdx)
    {
        if (startIdx + Channels > RawData.Length)
        {
            return 0;
        }
        
        if (Channels == 1)
        {
            return RawData[startIdx];
        }
        
        // RGB转灰度：0.299*R + 0.587*G + 0.114*B
        return (0.299 * RawData[startIdx]) + 
               (0.587 * RawData[startIdx + 1]) + 
               (0.114 * RawData[startIdx + 2]);
    }
    
    /// <summary>
    /// 计算标准差
    /// </summary>
    private double CalculateStdDev(List<double> values)
    {
        if (values.Count == 0) return 0;
        
        double mean = values.Average();
        double sumSquaredDiff = values.Sum(v => (v - mean) * (v - mean));
        return Math.Sqrt(sumSquaredDiff / values.Count);
    }
}
