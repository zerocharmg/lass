using IntelligentAI.Core;

namespace IntelligentAI.Memory;

/// <summary>
/// 记忆系统实现 - 管理短期、长期记忆和经验反思
/// </summary>
public class MemorySystem : IMemorySystem
{
    private readonly Dictionary<string, IMemory> _allMemories;
    private readonly int _shortTermCapacity;
    private readonly int _workingMemoryCapacity;
    private readonly double _consolidationThreshold;
    
    /// <summary>
    /// 短期记忆存储
    /// </summary>
    private readonly List<IMemory> _shortTermMemory;
    
    /// <summary>
    /// 工作记忆存储
    /// </summary>
    private readonly List<IMemory> _workingMemory;
    
    /// <summary>
    /// 长期记忆存储
    /// </summary>
    private readonly List<IMemory> _longTermMemory;
    
    public MemorySystem(
        int shortTermCapacity = 20,
        int workingMemoryCapacity = 7,
        double consolidationThreshold = 0.6)
    {
        _allMemories = new Dictionary<string, IMemory>();
        _shortTermCapacity = shortTermCapacity;
        _workingMemoryCapacity = workingMemoryCapacity;
        _consolidationThreshold = consolidationThreshold;
        
        _shortTermMemory = new List<IMemory>();
        _workingMemory = new List<IMemory>();
        _longTermMemory = new List<IMemory>();
    }
    
    /// <summary>
    /// 存储新记忆
    /// </summary>
    public IMemory Store(object content, MemoryType type, double importance = 0.5)
    {
        if (content == null)
        {
            throw new ArgumentNullException(nameof(content));
        }
        
        var memory = new Core.Memory(content, type)
        {
            Importance = importance
        };
        
        _allMemories[memory.Id] = memory;
        
        // 根据类型存储到不同的记忆库
        switch (type)
        {
            case MemoryType.ShortTerm:
                AddToShortTermMemory(memory);
                break;
                
            case MemoryType.Working:
                AddToWorkingMemory(memory);
                break;
                
            case MemoryType.LongTerm:
            case MemoryType.Episodic:
            case MemoryType.Semantic:
                _longTermMemory.Add(memory);
                break;
        }
        
        return memory;
    }
    
    /// <summary>
    /// 添加到短期记忆
    /// </summary>
    private void AddToShortTermMemory(IMemory memory)
    {
        _shortTermMemory.Add(memory);
        
        // 超过容量时，移除最旧且最不重要的记忆
        if (_shortTermMemory.Count > _shortTermCapacity)
        {
            var toRemove = _shortTermMemory
                .OrderBy(m => m.Importance)
                .ThenBy(m => m.LastAccessed)
                .First();
            
            _shortTermMemory.Remove(toRemove);
        }
    }
    
    /// <summary>
    /// 添加到工作记忆
    /// </summary>
    private void AddToWorkingMemory(IMemory memory)
    {
        _workingMemory.Add(memory);
        
        // 工作记忆容量有限（米勒定律：7±2）
        if (_workingMemory.Count > _workingMemoryCapacity)
        {
            var toRemove = _workingMemory
                .OrderBy(m => m.LastAccessed)
                .First();
            
            _workingMemory.Remove(toRemove);
        }
    }
    
    /// <summary>
    /// 检索记忆
    /// </summary>
    public IMemory? Retrieve(string memoryId)
    {
        if (_allMemories.TryGetValue(memoryId, out var memory))
        {
            // 记录访问
            if (memory is Core.Memory m)
            {
                m.RecordAccess();
            }
            
            return memory;
        }
        
        return null;
    }
    
    /// <summary>
    /// 根据内容搜索记忆
    /// </summary>
    public IEnumerable<IMemory> Search(string query, int maxResults = 10)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return Enumerable.Empty<IMemory>();
        }
        
        var results = new List<(IMemory Memory, double Score)>();
        
        foreach (var memory in _allMemories.Values)
        {
            double score = CalculateRelevanceScore(memory, query);
            
            if (score > 0)
            {
                results.Add((memory, score));
            }
        }
        
        return results
            .OrderByDescending(r => r.Score)
            .Take(maxResults)
            .Select(r =>
            {
                if (r.Memory is Core.Memory m)
                {
                    m.RecordAccess();
                }
                return r.Memory;
            });
    }
    
    /// <summary>
    /// 计算相关性分数
    /// </summary>
    private double CalculateRelevanceScore(IMemory memory, string query)
    {
        var contentString = memory.Content?.ToString() ?? string.Empty;
        
        // 简单的关键词匹配
        var queryWords = query.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var contentWords = contentString.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        
        int matches = queryWords.Count(qw => contentWords.Any(cw => cw.Contains(qw)));
        
        double baseScore = queryWords.Length > 0 ? (double)matches / queryWords.Length : 0;
        
        // 考虑记忆的重要性和新鲜度
        var freshnessScore = CalculateFreshnessScore(memory);
        
        return (baseScore * 0.7) + (memory.Importance * 0.2) + (freshnessScore * 0.1);
    }
    
    /// <summary>
    /// 计算新鲜度分数
    /// </summary>
    private double CalculateFreshnessScore(IMemory memory)
    {
        var timeSinceAccess = DateTime.UtcNow - memory.LastAccessed;
        var hoursSinceAccess = timeSinceAccess.TotalHours;
        
        // 24小时内的记忆得分较高
        return Math.Max(0, 1.0 - (hoursSinceAccess / 24.0));
    }
    
    /// <summary>
    /// 获取最近的记忆
    /// </summary>
    public IEnumerable<IMemory> GetRecentMemories(int count, MemoryType? type = null)
    {
        IEnumerable<IMemory> query = _allMemories.Values;
        
        if (type.HasValue)
        {
            query = query.Where(m => m.Type == type.Value);
        }
        
        return query
            .OrderByDescending(m => m.LastAccessed)
            .Take(count)
            .Select(m =>
            {
                if (m is Core.Memory mem)
                {
                    mem.RecordAccess();
                }
                return m;
            });
    }
    
    /// <summary>
    /// 获取重要记忆
    /// </summary>
    public IEnumerable<IMemory> GetImportantMemories(int count, double minImportance = 0.7)
    {
        return _allMemories.Values
            .Where(m => m.Importance >= minImportance)
            .OrderByDescending(m => m.Importance)
            .ThenByDescending(m => m.AccessCount)
            .Take(count)
            .Select(m =>
            {
                if (m is Core.Memory mem)
                {
                    mem.RecordAccess();
                }
                return m;
            });
    }
    
    /// <summary>
    /// 将短期记忆转化为长期记忆（巩固）
    /// </summary>
    public void ConsolidateMemories()
    {
        // 选择重要的短期记忆转化为长期记忆
        var toConsolidate = _shortTermMemory
            .Where(m => m is Core.Memory mem && mem.CalculateDecayScore() >= _consolidationThreshold)
            .ToList();
        
        foreach (var memory in toConsolidate)
        {
            // 更改类型为长期记忆
            if (memory is Core.Memory m)
            {
                m.Type = MemoryType.LongTerm;
                _longTermMemory.Add(m);
                _shortTermMemory.Remove(m);
            }
        }
    }
    
    /// <summary>
    /// 遗忘低重要性的记忆
    /// </summary>
    public int ForgetLowImportanceMemories(double threshold = 0.1)
    {
        var toForget = _allMemories.Values
            .Where(m => m is Core.Memory mem && mem.CalculateDecayScore() < threshold)
            .ToList();
        
        foreach (var memory in toForget)
        {
            _allMemories.Remove(memory.Id);
            _shortTermMemory.Remove(memory);
            _workingMemory.Remove(memory);
            // 长期记忆通常不遗忘
        }
        
        return toForget.Count;
    }
    
    /// <summary>
    /// 进行经验反思
    /// </summary>
    public ReflectionResult Reflect(TimeSpan period)
    {
        var endTime = DateTime.UtcNow;
        var startTime = endTime - period;
        
        var result = new ReflectionResult
        {
            StartTime = startTime,
            EndTime = endTime
        };
        
        // 获取时间段内的记忆
        var periodMemories = _allMemories.Values
            .Where(m => m.CreatedAt >= startTime && m.CreatedAt <= endTime)
            .OrderByDescending(m => m.Importance)
            .ToList();
        
        // 识别关键记忆
        result.KeyMemories = periodMemories
            .Take(10)
            .ToList();
        
        // 分析模式和生成见解
        result.Insights = GenerateInsights(periodMemories);
        
        // 情绪总结
        result.EmotionalSummary = SummarizeEmotions(periodMemories);
        
        // 创建反思记忆
        var reflectionContent = new ReflectionContent
        {
            Period = period,
            MemoryCount = periodMemories.Count,
            KeyInsights = result.Insights,
            EmotionalState = result.EmotionalSummary
        };
        
        Store(reflectionContent, MemoryType.Episodic, importance: 0.8);
        
        return result;
    }
    
    /// <summary>
    /// 生成见解
    /// </summary>
    private List<string> GenerateInsights(List<IMemory> memories)
    {
        var insights = new List<string>();
        
        if (memories.Count == 0)
        {
            return insights;
        }
        
        // 分析记忆类型分布
        var typeGroups = memories.GroupBy(m => m.Type);
        foreach (var group in typeGroups)
        {
            double percentage = (double)group.Count() / memories.Count * 100;
            insights.Add($"{group.Key}类型记忆占{percentage:F1}%");
        }
        
        // 识别高频访问的记忆
        var highAccessMemories = memories
            .Where(m => m.AccessCount > 3)
            .OrderByDescending(m => m.AccessCount)
            .Take(3);
        
        if (highAccessMemories.Any())
        {
            insights.Add($"高频访问记忆: {highAccessMemories.Count()}个，最高访问{highAccessMemories.First().AccessCount}次");
        }
        
        // 识别重要记忆
        var importantMemories = memories.Where(m => m.Importance > 0.7).ToList();
        if (importantMemories.Count != 0)
        {
            insights.Add($"高重要性记忆: {importantMemories.Count}个");
        }
        
        return insights;
    }
    
    /// <summary>
    /// 总结情绪状态
    /// </summary>
    private EmotionalState? SummarizeEmotions(List<IMemory> memories)
    {
        var emotionalMemories = memories
            .Where(m => m.AssociatedEmotion != null)
            .Select(m => m.AssociatedEmotion!)
            .ToList();
        
        if (emotionalMemories.Count == 0)
        {
            return null;
        }
        
        // 计算平均情绪状态
        return new EmotionalState
        {
            Name = "反思期间的平均情绪",
            Intensity = emotionalMemories.Average(e => e.Intensity),
            Valence = emotionalMemories.Average(e => e.Valence),
            Arousal = emotionalMemories.Average(e => e.Arousal)
        };
    }
    
    /// <summary>
    /// 获取记忆统计
    /// </summary>
    public MemoryStatistics GetStatistics()
    {
        return new MemoryStatistics
        {
            TotalMemories = _allMemories.Count,
            ShortTermCount = _shortTermMemory.Count,
            WorkingMemoryCount = _workingMemory.Count,
            LongTermCount = _longTermMemory.Count,
            AverageImportance = _allMemories.Values.Count != 0 ? _allMemories.Values.Average(m => m.Importance) : 0,
            MostAccessedMemory = _allMemories.Values.OrderByDescending(m => m.AccessCount).FirstOrDefault()
        };
    }
}

/// <summary>
/// 反思内容
/// </summary>
public class ReflectionContent
{
    public TimeSpan Period { get; set; }
    public int MemoryCount { get; set; }
    public List<string> KeyInsights { get; set; } = new();
    public EmotionalState? EmotionalState { get; set; }
}

/// <summary>
/// 记忆统计
/// </summary>
public class MemoryStatistics
{
    public int TotalMemories { get; set; }
    public int ShortTermCount { get; set; }
    public int WorkingMemoryCount { get; set; }
    public int LongTermCount { get; set; }
    public double AverageImportance { get; set; }
    public IMemory? MostAccessedMemory { get; set; }
}
