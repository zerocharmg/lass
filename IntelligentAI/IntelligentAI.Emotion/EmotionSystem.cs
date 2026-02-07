using IntelligentAI.Core;

namespace IntelligentAI.Emotion;

/// <summary>
/// 情绪系统实现 - 模拟动态的情绪和个性特质
/// </summary>
public class EmotionSystem : IEmotionSystem
{
    private EmotionalState _currentState;
    private readonly PersonalityTraits _personality;
    private readonly List<EmotionalState> _emotionHistory;
    private readonly int _maxHistorySize;
    private readonly EmotionalState _baselineState;
    private readonly double _emotionDecayRate;
    
    public EmotionalState CurrentState => _currentState;
    public PersonalityTraits Personality => _personality;
    
    public EmotionSystem(
        PersonalityTraits? personality = null,
        int maxHistorySize = 100,
        double emotionDecayRate = 0.1)
    {
        _personality = personality ?? PersonalityTraits.CreateDefault();
        _maxHistorySize = maxHistorySize;
        _emotionDecayRate = emotionDecayRate;
        _emotionHistory = new List<EmotionalState>();
        
        // 设置基线情绪状态（中性）
        _baselineState = new EmotionalState
        {
            Name = "中性",
            Intensity = 0.3,
            Valence = 0.0,
            Arousal = 0.3
        };
        
        _currentState = CloneEmotionalState(_baselineState);
    }
    
    /// <summary>
    /// 更新情绪状态
    /// </summary>
    public void UpdateEmotion(EmotionalStimulus stimulus)
    {
        if (stimulus == null)
        {
            throw new ArgumentNullException(nameof(stimulus));
        }
        
        // 保存当前状态到历史
        SaveCurrentStateToHistory();
        
        // 根据个性特质调整刺激影响
        var adjustedStimulus = AdjustStimulusForPersonality(stimulus);
        
        // 更新情绪维度
        UpdateEmotionalDimensions(adjustedStimulus);
        
        // 确定情绪名称
        _currentState.Name = DetermineEmotionName(_currentState);
        
        // 应用情绪衰减（向基线回归）
        ApplyEmotionDecay();
    }
    
    /// <summary>
    /// 保存当前状态到历史
    /// </summary>
    private void SaveCurrentStateToHistory()
    {
        var historicalState = CloneEmotionalState(_currentState);
        _emotionHistory.Add(historicalState);
        
        // 保持历史大小限制
        if (_emotionHistory.Count > _maxHistorySize)
        {
            _emotionHistory.RemoveAt(0);
        }
    }
    
    /// <summary>
    /// 根据个性特质调整刺激
    /// </summary>
    private EmotionalStimulus AdjustStimulusForPersonality(EmotionalStimulus stimulus)
    {
        var adjusted = new EmotionalStimulus
        {
            Type = stimulus.Type,
            Valence = stimulus.Valence,
            Arousal = stimulus.Arousal,
            Intensity = stimulus.Intensity,
            Timestamp = stimulus.Timestamp
        };
        
        // 神经质影响负面情绪的强度
        if (stimulus.Valence < 0)
        {
            adjusted.Intensity *= (1.0 + (_personality.Neuroticism * 0.5));
        }
        
        // 外向性影响唤醒度
        adjusted.Arousal *= (0.5 + (_personality.Extraversion * 0.5));
        
        // 开放性影响新体验的情绪反应
        if (stimulus.Type == StimulusType.NewConceptLearned)
        {
            adjusted.Valence += _personality.Openness * 0.2;
            adjusted.Intensity *= (1.0 + (_personality.Openness * 0.3));
        }
        
        return adjusted;
    }
    
    /// <summary>
    /// 更新情绪维度
    /// </summary>
    private void UpdateEmotionalDimensions(EmotionalStimulus stimulus)
    {
        // 更新效价（正面/负面）
        double valenceDelta = stimulus.Valence * stimulus.Intensity * 0.5;
        _currentState.Valence = Clamp(_currentState.Valence + valenceDelta, -1.0, 1.0);
        
        // 更新唤醒度
        double arousalDelta = stimulus.Arousal * stimulus.Intensity * 0.3;
        _currentState.Arousal = Clamp(_currentState.Arousal + arousalDelta, 0.0, 1.0);
        
        // 更新强度
        double intensityDelta = stimulus.Intensity * 0.4;
        _currentState.Intensity = Clamp(_currentState.Intensity + intensityDelta, 0.0, 1.0);
    }
    
    /// <summary>
    /// 确定情绪名称（基于效价和唤醒度的二维模型）
    /// </summary>
    private string DetermineEmotionName(EmotionalState state)
    {
        // 基于Russell的情绪环形模型
        if (state.Intensity < 0.2)
        {
            return "平静";
        }
        
        if (state.Valence > 0.3)
        {
            if (state.Arousal > 0.6)
            {
                return "兴奋";
            }
            else if (state.Arousal > 0.3)
            {
                return "快乐";
            }
            else
            {
                return "满足";
            }
        }
        else if (state.Valence < -0.3)
        {
            if (state.Arousal > 0.6)
            {
                return "焦虑";
            }
            else if (state.Arousal > 0.3)
            {
                return "沮丧";
            }
            else
            {
                return "悲伤";
            }
        }
        else
        {
            if (state.Arousal > 0.6)
            {
                return "紧张";
            }
            else
            {
                return "中性";
            }
        }
    }
    
    /// <summary>
    /// 应用情绪衰减（向基线回归）
    /// </summary>
    private void ApplyEmotionDecay()
    {
        _currentState.Intensity = Lerp(_currentState.Intensity, _baselineState.Intensity, _emotionDecayRate);
        _currentState.Valence = Lerp(_currentState.Valence, _baselineState.Valence, _emotionDecayRate);
        _currentState.Arousal = Lerp(_currentState.Arousal, _baselineState.Arousal, _emotionDecayRate);
    }
    
    /// <summary>
    /// 获取情绪历史
    /// </summary>
    public IEnumerable<EmotionalState> GetEmotionHistory(int count)
    {
        return _emotionHistory.TakeLast(count);
    }
    
    /// <summary>
    /// 重置情绪到基线状态
    /// </summary>
    public void ResetToBaseline()
    {
        _currentState = CloneEmotionalState(_baselineState);
    }
    
    /// <summary>
    /// 克隆情绪状态
    /// </summary>
    private EmotionalState CloneEmotionalState(EmotionalState state)
    {
        return new EmotionalState
        {
            Name = state.Name,
            Intensity = state.Intensity,
            Valence = state.Valence,
            Arousal = state.Arousal
        };
    }
    
    /// <summary>
    /// 限制值在范围内
    /// </summary>
    private double Clamp(double value, double min, double max)
    {
        return Math.Max(min, Math.Min(max, value));
    }
    
    /// <summary>
    /// 线性插值
    /// </summary>
    private double Lerp(double a, double b, double t)
    {
        return a + ((b - a) * t);
    }
    
    /// <summary>
    /// 分析情绪趋势
    /// </summary>
    public EmotionTrendAnalysis AnalyzeTrend(int windowSize = 10)
    {
        var recentHistory = _emotionHistory.TakeLast(windowSize).ToList();
        
        if (recentHistory.Count < 2)
        {
            return new EmotionTrendAnalysis
            {
                Trend = EmotionTrend.Stable,
                AverageValence = _currentState.Valence,
                AverageArousal = _currentState.Arousal,
                AverageIntensity = _currentState.Intensity
            };
        }
        
        var valenceTrend = CalculateTrend(recentHistory.Select(e => e.Valence).ToList());
        var arousalTrend = CalculateTrend(recentHistory.Select(e => e.Arousal).ToList());
        var intensityTrend = CalculateTrend(recentHistory.Select(e => e.Intensity).ToList());
        
        var analysis = new EmotionTrendAnalysis
        {
            AverageValence = recentHistory.Average(e => e.Valence),
            AverageArousal = recentHistory.Average(e => e.Arousal),
            AverageIntensity = recentHistory.Average(e => e.Intensity),
            ValenceChange = valenceTrend,
            ArousalChange = arousalTrend,
            IntensityChange = intensityTrend
        };
        
        // 确定总体趋势
        if (valenceTrend > 0.1)
        {
            analysis.Trend = EmotionTrend.Improving;
        }
        else if (valenceTrend < -0.1)
        {
            analysis.Trend = EmotionTrend.Declining;
        }
        else if (intensityTrend > 0.1)
        {
            analysis.Trend = EmotionTrend.Intensifying;
        }
        else if (intensityTrend < -0.1)
        {
            analysis.Trend = EmotionTrend.Calming;
        }
        else
        {
            analysis.Trend = EmotionTrend.Stable;
        }
        
        return analysis;
    }
    
    /// <summary>
    /// 计算趋势（简单线性回归斜率）
    /// </summary>
    private double CalculateTrend(List<double> values)
    {
        if (values.Count < 2)
        {
            return 0;
        }
        
        double sumX = 0, sumY = 0, sumXY = 0, sumX2 = 0;
        int n = values.Count;
        
        for (int i = 0; i < n; i++)
        {
            sumX += i;
            sumY += values[i];
            sumXY += i * values[i];
            sumX2 += i * i;
        }
        
        double slope = ((n * sumXY) - (sumX * sumY)) / ((n * sumX2) - (sumX * sumX));
        return slope;
    }
    
    /// <summary>
    /// 创建情绪刺激的便捷方法
    /// </summary>
    public static EmotionalStimulus CreateStimulus(
        StimulusType type,
        double intensity = 0.5,
        double? valence = null,
        double? arousal = null)
    {
        var stimulus = new EmotionalStimulus
        {
            Type = type,
            Intensity = intensity,
            Timestamp = DateTime.UtcNow
        };
        
        // 根据类型设置默认值
        switch (type)
        {
            case StimulusType.PositiveFeedback:
                stimulus.Valence = valence ?? 0.8;
                stimulus.Arousal = arousal ?? 0.6;
                break;
                
            case StimulusType.NegativeFeedback:
                stimulus.Valence = valence ?? -0.8;
                stimulus.Arousal = arousal ?? 0.7;
                break;
                
            case StimulusType.NewConceptLearned:
                stimulus.Valence = valence ?? 0.5;
                stimulus.Arousal = arousal ?? 0.5;
                break;
                
            case StimulusType.ConceptRecognized:
                stimulus.Valence = valence ?? 0.6;
                stimulus.Arousal = arousal ?? 0.4;
                break;
                
            case StimulusType.ConceptRecognitionFailed:
                stimulus.Valence = valence ?? -0.5;
                stimulus.Arousal = arousal ?? 0.5;
                break;
                
            case StimulusType.SocialInteraction:
                stimulus.Valence = valence ?? 0.3;
                stimulus.Arousal = arousal ?? 0.4;
                break;
                
            default:
                stimulus.Valence = valence ?? 0.0;
                stimulus.Arousal = arousal ?? 0.3;
                break;
        }
        
        return stimulus;
    }
}

/// <summary>
/// 情绪趋势分析
/// </summary>
public class EmotionTrendAnalysis
{
    /// <summary>
    /// 趋势类型
    /// </summary>
    public EmotionTrend Trend { get; set; }
    
    /// <summary>
    /// 平均效价
    /// </summary>
    public double AverageValence { get; set; }
    
    /// <summary>
    /// 平均唤醒度
    /// </summary>
    public double AverageArousal { get; set; }
    
    /// <summary>
    /// 平均强度
    /// </summary>
    public double AverageIntensity { get; set; }
    
    /// <summary>
    /// 效价变化
    /// </summary>
    public double ValenceChange { get; set; }
    
    /// <summary>
    /// 唤醒度变化
    /// </summary>
    public double ArousalChange { get; set; }
    
    /// <summary>
    /// 强度变化
    /// </summary>
    public double IntensityChange { get; set; }
}

/// <summary>
/// 情绪趋势
/// </summary>
public enum EmotionTrend
{
    /// <summary>改善中</summary>
    Improving,
    /// <summary>下降中</summary>
    Declining,
    /// <summary>稳定</summary>
    Stable,
    /// <summary>增强中</summary>
    Intensifying,
    /// <summary>平静中</summary>
    Calming
}
