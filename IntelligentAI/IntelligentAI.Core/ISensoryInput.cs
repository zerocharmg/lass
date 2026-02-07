namespace IntelligentAI.Core;

/// <summary>
/// 感官输入接口 - 所有感官输入的基础接口
/// </summary>
public interface ISensoryInput
{
    /// <summary>
    /// 输入类型（视觉、听觉等）
    /// </summary>
    SensoryType Type { get; }
    
    /// <summary>
    /// 时间戳
    /// </summary>
    DateTime Timestamp { get; }
    
    /// <summary>
    /// 原始数据
    /// </summary>
    byte[] RawData { get; }
    
    /// <summary>
    /// 获取输入的特征向量
    /// </summary>
    double[] GetFeatureVector();
}

/// <summary>
/// 感官类型枚举
/// </summary>
public enum SensoryType
{
    /// <summary>视觉</summary>
    Visual,
    /// <summary>听觉</summary>
    Auditory,
    /// <summary>触觉</summary>
    Tactile,
    /// <summary>其他</summary>
    Other
}
