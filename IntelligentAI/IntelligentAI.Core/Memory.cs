namespace IntelligentAI.Core;

/// <summary>
/// 记忆的基础实现
/// </summary>
public class Memory : IMemory
{
    public string Id { get; }
    public MemoryType Type { get; set; }
    public object Content { get; set; }
    public DateTime CreatedAt { get; }
    public DateTime LastAccessed { get; set; }
    public double Importance { get; set; }
    public int AccessCount { get; set; }
    public EmotionalState? AssociatedEmotion { get; set; }
    
    /// <summary>
    /// 相关联的概念ID列表
    /// </summary>
    public List<string> RelatedConceptIds { get; set; }
    
    public Memory(object content, MemoryType type = MemoryType.ShortTerm)
    {
        Id = Guid.NewGuid().ToString();
        Content = content;
        Type = type;
        CreatedAt = DateTime.UtcNow;
        LastAccessed = DateTime.UtcNow;
        Importance = 0.5;
        AccessCount = 0;
        RelatedConceptIds = new List<string>();
    }
    
    /// <summary>
    /// 记录访问
    /// </summary>
    public void RecordAccess()
    {
        LastAccessed = DateTime.UtcNow;
        AccessCount++;
    }
    
    /// <summary>
    /// 计算记忆的衰减分数（基于时间和访问次数）
    /// </summary>
    public double CalculateDecayScore()
    {
        var timeSinceAccess = DateTime.UtcNow - LastAccessed;
        var hoursSinceAccess = timeSinceAccess.TotalHours;
        
        // 使用指数衰减模型
        var timeDecay = Math.Exp(-hoursSinceAccess / 24.0); // 24小时半衰期
        
        // 访问次数提高记忆强度
        var accessBonus = Math.Min(1.0, AccessCount / 10.0);
        
        return Importance * (timeDecay + accessBonus) / 2.0;
    }
}
