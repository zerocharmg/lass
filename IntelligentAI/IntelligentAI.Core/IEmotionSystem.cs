namespace IntelligentAI.Core;

/// <summary>
/// 情绪系统接口
/// </summary>
public interface IEmotionSystem
{
    /// <summary>
    /// 当前情绪状态
    /// </summary>
    EmotionalState CurrentState { get; }
    
    /// <summary>
    /// 个性特质
    /// </summary>
    PersonalityTraits Personality { get; }
    
    /// <summary>
    /// 更新情绪状态
    /// </summary>
    void UpdateEmotion(EmotionalStimulus stimulus);
    
    /// <summary>
    /// 获取情绪历史
    /// </summary>
    IEnumerable<EmotionalState> GetEmotionHistory(int count);
    
    /// <summary>
    /// 重置情绪到基线状态
    /// </summary>
    void ResetToBaseline();
}

/// <summary>
/// 情绪刺激
/// </summary>
public class EmotionalStimulus
{
    /// <summary>
    /// 刺激类型
    /// </summary>
    public StimulusType Type { get; set; }
    
    /// <summary>
    /// 效价（正面/负面）
    /// </summary>
    public double Valence { get; set; }
    
    /// <summary>
    /// 唤醒度
    /// </summary>
    public double Arousal { get; set; }
    
    /// <summary>
    /// 强度
    /// </summary>
    public double Intensity { get; set; }
    
    /// <summary>
    /// 时间戳
    /// </summary>
    public DateTime Timestamp { get; set; }
}

/// <summary>
/// 刺激类型
/// </summary>
public enum StimulusType
{
    /// <summary>正面反馈</summary>
    PositiveFeedback,
    /// <summary>负面反馈</summary>
    NegativeFeedback,
    /// <summary>新概念学习</summary>
    NewConceptLearned,
    /// <summary>概念识别成功</summary>
    ConceptRecognized,
    /// <summary>概念识别失败</summary>
    ConceptRecognitionFailed,
    /// <summary>社交互动</summary>
    SocialInteraction,
    /// <summary>其他</summary>
    Other
}

/// <summary>
/// 个性特质（基于大五人格模型）
/// </summary>
public class PersonalityTraits
{
    /// <summary>
    /// 开放性 (0-1)
    /// </summary>
    public double Openness { get; set; }
    
    /// <summary>
    /// 尽责性 (0-1)
    /// </summary>
    public double Conscientiousness { get; set; }
    
    /// <summary>
    /// 外向性 (0-1)
    /// </summary>
    public double Extraversion { get; set; }
    
    /// <summary>
    /// 宜人性 (0-1)
    /// </summary>
    public double Agreeableness { get; set; }
    
    /// <summary>
    /// 神经质 (0-1)
    /// </summary>
    public double Neuroticism { get; set; }
    
    /// <summary>
    /// 创建默认的个性特质（中性）
    /// </summary>
    public static PersonalityTraits CreateDefault()
    {
        return new PersonalityTraits
        {
            Openness = 0.5,
            Conscientiousness = 0.5,
            Extraversion = 0.5,
            Agreeableness = 0.5,
            Neuroticism = 0.5
        };
    }
}
