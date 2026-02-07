using IntelligentAI.Core;

namespace IntelligentAI.Perception;

/// <summary>
/// 多模态感知系统 - 整合视觉和听觉输入
/// </summary>
public class MultimodalPerception
{
    /// <summary>
    /// 感知历史记录
    /// </summary>
    private readonly List<ISensoryInput> _perceptionHistory;
    
    /// <summary>
    /// 最大历史记录数
    /// </summary>
    private readonly int _maxHistorySize;
    
    public MultimodalPerception(int maxHistorySize = 1000)
    {
        _perceptionHistory = new List<ISensoryInput>();
        _maxHistorySize = maxHistorySize;
    }
    
    /// <summary>
    /// 处理感官输入
    /// </summary>
    public PerceptionResult ProcessInput(ISensoryInput input)
    {
        if (input == null)
        {
            throw new ArgumentNullException(nameof(input));
        }
        
        // 添加到历史记录
        _perceptionHistory.Add(input);
        
        // 保持历史记录大小限制
        if (_perceptionHistory.Count > _maxHistorySize)
        {
            _perceptionHistory.RemoveRange(0, _perceptionHistory.Count - _maxHistorySize);
        }
        
        // 提取特征
        var features = input.GetFeatureVector();
        
        // 创建感知结果
        var result = new PerceptionResult
        {
            InputType = input.Type,
            Timestamp = input.Timestamp,
            FeatureVector = features,
            RawInput = input
        };
        
        return result;
    }
    
    /// <summary>
    /// 融合多个感官输入
    /// </summary>
    public PerceptionResult FuseInputs(params ISensoryInput[] inputs)
    {
        if (inputs == null || inputs.Length == 0)
        {
            throw new ArgumentException("至少需要一个输入", nameof(inputs));
        }
        
        // 提取所有输入的特征
        var allFeatures = new List<double>();
        
        foreach (var input in inputs)
        {
            var features = input.GetFeatureVector();
            allFeatures.AddRange(features);
        }
        
        // 创建融合结果
        var result = new PerceptionResult
        {
            InputType = SensoryType.Other, // 多模态融合
            Timestamp = DateTime.UtcNow,
            FeatureVector = allFeatures.ToArray(),
            RawInput = null,
            IsMultimodal = true,
            SourceInputs = inputs.ToList()
        };
        
        return result;
    }
    
    /// <summary>
    /// 获取最近的感知历史
    /// </summary>
    public IEnumerable<ISensoryInput> GetRecentHistory(int count, SensoryType? filterType = null)
    {
        var query = _perceptionHistory.AsEnumerable();
        
        if (filterType.HasValue)
        {
            query = query.Where(p => p.Type == filterType.Value);
        }
        
        return query.TakeLast(count);
    }
    
    /// <summary>
    /// 清除感知历史
    /// </summary>
    public void ClearHistory()
    {
        _perceptionHistory.Clear();
    }
    
    /// <summary>
    /// 检测时间窗口内的模式
    /// </summary>
    public List<PerceptionPattern> DetectPatterns(TimeSpan timeWindow)
    {
        var patterns = new List<PerceptionPattern>();
        var cutoffTime = DateTime.UtcNow - timeWindow;
        
        // 获取时间窗口内的输入
        var recentInputs = _perceptionHistory
            .Where(p => p.Timestamp >= cutoffTime)
            .ToList();
        
        if (recentInputs.Count == 0)
        {
            return patterns;
        }
        
        // 按类型分组
        var groupedByType = recentInputs.GroupBy(p => p.Type);
        
        foreach (var group in groupedByType)
        {
            if (group.Count() >= 2)
            {
                patterns.Add(new PerceptionPattern
                {
                    Type = group.Key,
                    Frequency = group.Count(),
                    TimeWindow = timeWindow,
                    AverageInterval = CalculateAverageInterval(group.ToList())
                });
            }
        }
        
        return patterns;
    }
    
    /// <summary>
    /// 计算平均时间间隔
    /// </summary>
    private TimeSpan CalculateAverageInterval(List<ISensoryInput> inputs)
    {
        if (inputs.Count < 2)
        {
            return TimeSpan.Zero;
        }
        
        var sortedInputs = inputs.OrderBy(i => i.Timestamp).ToList();
        var intervals = new List<TimeSpan>();
        
        for (int i = 1; i < sortedInputs.Count; i++)
        {
            intervals.Add(sortedInputs[i].Timestamp - sortedInputs[i - 1].Timestamp);
        }
        
        var averageTicks = intervals.Average(ts => ts.Ticks);
        return TimeSpan.FromTicks((long)averageTicks);
    }
}

/// <summary>
/// 感知结果
/// </summary>
public class PerceptionResult
{
    /// <summary>
    /// 输入类型
    /// </summary>
    public SensoryType InputType { get; set; }
    
    /// <summary>
    /// 时间戳
    /// </summary>
    public DateTime Timestamp { get; set; }
    
    /// <summary>
    /// 特征向量
    /// </summary>
    public double[] FeatureVector { get; set; } = Array.Empty<double>();
    
    /// <summary>
    /// 原始输入
    /// </summary>
    public ISensoryInput? RawInput { get; set; }
    
    /// <summary>
    /// 是否为多模态融合结果
    /// </summary>
    public bool IsMultimodal { get; set; }
    
    /// <summary>
    /// 源输入列表（多模态情况下）
    /// </summary>
    public List<ISensoryInput> SourceInputs { get; set; } = new();
}

/// <summary>
/// 感知模式
/// </summary>
public class PerceptionPattern
{
    /// <summary>
    /// 感知类型
    /// </summary>
    public SensoryType Type { get; set; }
    
    /// <summary>
    /// 频率
    /// </summary>
    public int Frequency { get; set; }
    
    /// <summary>
    /// 时间窗口
    /// </summary>
    public TimeSpan TimeWindow { get; set; }
    
    /// <summary>
    /// 平均间隔
    /// </summary>
    public TimeSpan AverageInterval { get; set; }
}
