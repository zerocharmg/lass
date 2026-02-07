namespace IntelligentAI.Core;

/// <summary>
/// 记忆系统接口
/// </summary>
public interface IMemorySystem
{
    /// <summary>
    /// 存储新记忆
    /// </summary>
    IMemory Store(object content, MemoryType type, double importance = 0.5);
    
    /// <summary>
    /// 检索记忆
    /// </summary>
    IMemory? Retrieve(string memoryId);
    
    /// <summary>
    /// 根据内容搜索记忆
    /// </summary>
    IEnumerable<IMemory> Search(string query, int maxResults = 10);
    
    /// <summary>
    /// 获取最近的记忆
    /// </summary>
    IEnumerable<IMemory> GetRecentMemories(int count, MemoryType? type = null);
    
    /// <summary>
    /// 获取重要记忆
    /// </summary>
    IEnumerable<IMemory> GetImportantMemories(int count, double minImportance = 0.7);
    
    /// <summary>
    /// 将短期记忆转化为长期记忆
    /// </summary>
    void ConsolidateMemories();
    
    /// <summary>
    /// 遗忘低重要性的记忆
    /// </summary>
    int ForgetLowImportanceMemories(double threshold = 0.1);
    
    /// <summary>
    /// 进行经验反思
    /// </summary>
    ReflectionResult Reflect(TimeSpan period);
}

/// <summary>
/// 反思结果
/// </summary>
public class ReflectionResult
{
    /// <summary>
    /// 反思的时间段
    /// </summary>
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    
    /// <summary>
    /// 关键记忆
    /// </summary>
    public List<IMemory> KeyMemories { get; set; } = new();
    
    /// <summary>
    /// 学到的模式或见解
    /// </summary>
    public List<string> Insights { get; set; } = new();
    
    /// <summary>
    /// 情绪总结
    /// </summary>
    public EmotionalState? EmotionalSummary { get; set; }
}
