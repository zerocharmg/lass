namespace IntelligentAI.Core;

/// <summary>
/// 记忆接口 - 定义记忆的基本结构
/// </summary>
public interface IMemory
{
    /// <summary>
    /// 记忆ID
    /// </summary>
    string Id { get; }
    
    /// <summary>
    /// 记忆类型
    /// </summary>
    MemoryType Type { get; }
    
    /// <summary>
    /// 记忆内容
    /// </summary>
    object Content { get; }
    
    /// <summary>
    /// 创建时间
    /// </summary>
    DateTime CreatedAt { get; }
    
    /// <summary>
    /// 最后访问时间
    /// </summary>
    DateTime LastAccessed { get; set; }
    
    /// <summary>
    /// 重要性分数（0-1）
    /// </summary>
    double Importance { get; set; }
    
    /// <summary>
    /// 访问次数
    /// </summary>
    int AccessCount { get; set; }
    
    /// <summary>
    /// 相关联的情绪状态
    /// </summary>
    EmotionalState? AssociatedEmotion { get; set; }
}

/// <summary>
/// 记忆类型
/// </summary>
public enum MemoryType
{
    /// <summary>短期记忆</summary>
    ShortTerm,
    /// <summary>长期记忆</summary>
    LongTerm,
    /// <summary>工作记忆</summary>
    Working,
    /// <summary>情节记忆</summary>
    Episodic,
    /// <summary>语义记忆</summary>
    Semantic
}

/// <summary>
/// 情绪状态
/// </summary>
public class EmotionalState
{
    /// <summary>
    /// 情绪名称
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// 情绪强度（0-1）
    /// </summary>
    public double Intensity { get; set; }
    
    /// <summary>
    /// 效价（正面/负面，-1到1）
    /// </summary>
    public double Valence { get; set; }
    
    /// <summary>
    /// 唤醒度（0-1）
    /// </summary>
    public double Arousal { get; set; }
}
