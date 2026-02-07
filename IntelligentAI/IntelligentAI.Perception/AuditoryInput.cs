using IntelligentAI.Core;

namespace IntelligentAI.Perception;

/// <summary>
/// 听觉输入 - 表示音频输入
/// </summary>
public class AuditoryInput : ISensoryInput
{
    public SensoryType Type => SensoryType.Auditory;
    public DateTime Timestamp { get; }
    public byte[] RawData { get; }
    
    /// <summary>
    /// 采样率（Hz）
    /// </summary>
    public int SampleRate { get; }
    
    /// <summary>
    /// 声道数
    /// </summary>
    public int Channels { get; }
    
    /// <summary>
    /// 位深度
    /// </summary>
    public int BitDepth { get; }
    
    /// <summary>
    /// 预计算的特征向量
    /// </summary>
    private double[]? _cachedFeatureVector;
    
    public AuditoryInput(byte[] audioData, int sampleRate = 44100, int channels = 1, int bitDepth = 16)
    {
        RawData = audioData ?? throw new ArgumentNullException(nameof(audioData));
        SampleRate = sampleRate;
        Channels = channels;
        BitDepth = bitDepth;
        Timestamp = DateTime.UtcNow;
    }
    
    /// <summary>
    /// 提取听觉特征向量
    /// </summary>
    public double[] GetFeatureVector()
    {
        if (_cachedFeatureVector != null)
        {
            return _cachedFeatureVector;
        }
        
        // 提取音频特征：
        // 1. 能量特征
        // 2. 过零率
        // 3. 频谱特征
        // 4. MFCC（简化版）
        
        var features = new List<double>();
        
        // 能量特征
        features.AddRange(ExtractEnergyFeatures());
        
        // 过零率
        features.Add(CalculateZeroCrossingRate());
        
        // 频谱质心
        features.Add(CalculateSpectralCentroid());
        
        // 简化的频谱特征
        features.AddRange(ExtractSpectralFeatures());
        
        _cachedFeatureVector = features.ToArray();
        return _cachedFeatureVector;
    }
    
    /// <summary>
    /// 提取能量特征
    /// </summary>
    private double[] ExtractEnergyFeatures()
    {
        var features = new double[3]; // 平均能量、最大能量、能量方差
        
        try
        {
            var samples = ConvertToSamples();
            if (samples.Length == 0)
            {
                return features;
            }
            
            // 计算能量
            var energies = new double[samples.Length];
            for (int i = 0; i < samples.Length; i++)
            {
                energies[i] = samples[i] * samples[i];
            }
            
            features[0] = energies.Average();
            features[1] = energies.Max();
            features[2] = CalculateVariance(energies);
        }
        catch (Exception)
        {
            Array.Fill(features, 0.0);
        }
        
        return features;
    }
    
    /// <summary>
    /// 计算过零率（Zero Crossing Rate）
    /// </summary>
    private double CalculateZeroCrossingRate()
    {
        try
        {
            var samples = ConvertToSamples();
            if (samples.Length < 2)
            {
                return 0;
            }
            
            int zeroCrossings = 0;
            for (int i = 1; i < samples.Length; i++)
            {
                if ((samples[i] >= 0 && samples[i - 1] < 0) || 
                    (samples[i] < 0 && samples[i - 1] >= 0))
                {
                    zeroCrossings++;
                }
            }
            
            return (double)zeroCrossings / (samples.Length - 1);
        }
        catch (Exception)
        {
            return 0;
        }
    }
    
    /// <summary>
    /// 计算频谱质心（Spectral Centroid）
    /// </summary>
    private double CalculateSpectralCentroid()
    {
        try
        {
            var samples = ConvertToSamples();
            if (samples.Length == 0)
            {
                return 0;
            }
            
            // 简化的频谱计算（使用样本的加权平均）
            double weightedSum = 0;
            double totalMagnitude = 0;
            
            for (int i = 0; i < samples.Length; i++)
            {
                double magnitude = Math.Abs(samples[i]);
                weightedSum += i * magnitude;
                totalMagnitude += magnitude;
            }
            
            return totalMagnitude > 0 ? weightedSum / totalMagnitude / samples.Length : 0;
        }
        catch (Exception)
        {
            return 0;
        }
    }
    
    /// <summary>
    /// 提取频谱特征（简化版）
    /// </summary>
    private double[] ExtractSpectralFeatures()
    {
        var features = new double[8]; // 8个频带的能量
        
        try
        {
            var samples = ConvertToSamples();
            if (samples.Length == 0)
            {
                return features;
            }
            
            // 将频谱分为8个频带
            int bandSize = samples.Length / 8;
            
            for (int band = 0; band < 8; band++)
            {
                int start = band * bandSize;
                int end = Math.Min((band + 1) * bandSize, samples.Length);
                
                double bandEnergy = 0;
                for (int i = start; i < end; i++)
                {
                    bandEnergy += samples[i] * samples[i];
                }
                
                features[band] = bandEnergy / (end - start);
            }
        }
        catch (Exception)
        {
            Array.Fill(features, 0.0);
        }
        
        return features;
    }
    
    /// <summary>
    /// 将字节数据转换为归一化的样本
    /// </summary>
    private double[] ConvertToSamples()
    {
        try
        {
            int bytesPerSample = BitDepth / 8;
            int totalSamples = RawData.Length / bytesPerSample / Channels;
            var samples = new double[totalSamples];
            
            for (int i = 0; i < totalSamples; i++)
            {
                int byteIndex = i * bytesPerSample * Channels;
                
                if (byteIndex + bytesPerSample <= RawData.Length)
                {
                    // 只处理第一个声道
                    if (BitDepth == 16)
                    {
                        short sample = BitConverter.ToInt16(RawData, byteIndex);
                        samples[i] = sample / 32768.0; // 归一化到[-1, 1]
                    }
                    else if (BitDepth == 8)
                    {
                        samples[i] = (RawData[byteIndex] - 128) / 128.0; // 归一化到[-1, 1]
                    }
                }
            }
            
            return samples;
        }
        catch (Exception)
        {
            return Array.Empty<double>();
        }
    }
    
    /// <summary>
    /// 计算方差
    /// </summary>
    private double CalculateVariance(double[] values)
    {
        if (values.Length == 0) return 0;
        
        double mean = values.Average();
        double sumSquaredDiff = values.Sum(v => (v - mean) * (v - mean));
        return sumSquaredDiff / values.Length;
    }
}
