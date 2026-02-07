namespace IntelligentAI.Core;

/// <summary>
/// 智能AI代理 - 集成所有子系统的主类
/// </summary>
public class IntelligentAIAgent
{
    /// <summary>
    /// 概念学习系统
    /// </summary>
    public IConceptLearningSystem ConceptLearning { get; }
    
    /// <summary>
    /// 记忆系统
    /// </summary>
    public IMemorySystem MemorySystem { get; }
    
    /// <summary>
    /// 情绪系统
    /// </summary>
    public IEmotionSystem EmotionSystem { get; }
    
    /// <summary>
    /// 代理ID
    /// </summary>
    public string Id { get; }
    
    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; }
    
    public IntelligentAIAgent(
        IConceptLearningSystem conceptLearning,
        IMemorySystem memorySystem,
        IEmotionSystem emotionSystem)
    {
        ConceptLearning = conceptLearning ?? throw new ArgumentNullException(nameof(conceptLearning));
        MemorySystem = memorySystem ?? throw new ArgumentNullException(nameof(memorySystem));
        EmotionSystem = emotionSystem ?? throw new ArgumentNullException(nameof(emotionSystem));
        
        Id = Guid.NewGuid().ToString();
        CreatedAt = DateTime.UtcNow;
    }
    
    /// <summary>
    /// 处理感官输入并学习
    /// </summary>
    public AgentResponse ProcessInput(ISensoryInput input, string? conceptName = null)
    {
        var response = new AgentResponse
        {
            Timestamp = DateTime.UtcNow,
            Input = input
        };
        
        try
        {
            // 1. 尝试识别概念
            var recognition = ConceptLearning.RecognizeConcept(input);
            response.RecognitionResult = recognition;
            
            IConcept concept;
            
            if (recognition.IsRecognized && recognition.RecognizedConcept != null)
            {
                // 识别成功
                concept = recognition.RecognizedConcept;
                response.Action = "概念识别成功";
                response.Message = $"识别到概念: {concept.Name}，置信度: {recognition.Confidence:F2}";
                
                // 更新概念
                concept.UpdateFromInput(input);
                
                // 触发正面情绪
                var stimulus = new EmotionalStimulus
                {
                    Type = StimulusType.ConceptRecognized,
                    Valence = 0.5 + (recognition.Confidence * 0.3),
                    Arousal = 0.4,
                    Intensity = 0.6,
                    Timestamp = DateTime.UtcNow
                };
                EmotionSystem.UpdateEmotion(stimulus);
            }
            else
            {
                // 学习新概念
                concept = ConceptLearning.LearnFromInput(input, conceptName);
                response.Action = "学习新概念";
                response.Message = $"学习了新概念: {concept.Name}";
                
                // 触发学习情绪
                var stimulus = new EmotionalStimulus
                {
                    Type = StimulusType.NewConceptLearned,
                    Valence = 0.6,
                    Arousal = 0.5,
                    Intensity = 0.7,
                    Timestamp = DateTime.UtcNow
                };
                EmotionSystem.UpdateEmotion(stimulus);
            }
            
            response.Concept = concept;
            
            // 2. 存储记忆
            var memoryContent = new ConceptMemory
            {
                ConceptId = concept.Id,
                ConceptName = concept.Name,
                InputType = input.Type,
                Timestamp = input.Timestamp,
                WasRecognized = recognition.IsRecognized,
                Confidence = recognition.Confidence
            };
            
            var memory = MemorySystem.Store(
                memoryContent,
                MemoryType.Episodic,
                importance: recognition.IsRecognized ? 0.6 : 0.8
            );
            
            memory.AssociatedEmotion = EmotionSystem.CurrentState;
            response.MemoryId = memory.Id;
            
            // 3. 记录当前情绪状态
            response.EmotionalState = EmotionSystem.CurrentState;
            
            response.Success = true;
        }
        catch (Exception ex)
        {
            response.Success = false;
            response.Message = $"处理失败: {ex.Message}";
            response.Action = "错误";
        }
        
        return response;
    }
    
    /// <summary>
    /// 执行自我反思
    /// </summary>
    public ReflectionResult PerformReflection(TimeSpan period)
    {
        var result = MemorySystem.Reflect(period);
        
        // 反思可能影响情绪
        var stimulus = new EmotionalStimulus
        {
            Type = StimulusType.Other,
            Valence = 0.2,
            Arousal = 0.3,
            Intensity = 0.4,
            Timestamp = DateTime.UtcNow
        };
        EmotionSystem.UpdateEmotion(stimulus);
        
        return result;
    }
    
    /// <summary>
    /// 巩固记忆
    /// </summary>
    public void ConsolidateMemories()
    {
        MemorySystem.ConsolidateMemories();
    }
    
    /// <summary>
    /// 获取系统状态
    /// </summary>
    public AgentStatus GetStatus()
    {
        return new AgentStatus
        {
            AgentId = Id,
            Timestamp = DateTime.UtcNow,
            ConceptCount = ConceptLearning.Concepts.Count,
            CurrentEmotion = EmotionSystem.CurrentState,
            Personality = EmotionSystem.Personality
        };
    }
}

/// <summary>
/// 代理响应
/// </summary>
public class AgentResponse
{
    /// <summary>
    /// 时间戳
    /// </summary>
    public DateTime Timestamp { get; set; }
    
    /// <summary>
    /// 是否成功
    /// </summary>
    public bool Success { get; set; }
    
    /// <summary>
    /// 执行的动作
    /// </summary>
    public string Action { get; set; } = string.Empty;
    
    /// <summary>
    /// 消息
    /// </summary>
    public string Message { get; set; } = string.Empty;
    
    /// <summary>
    /// 输入
    /// </summary>
    public ISensoryInput? Input { get; set; }
    
    /// <summary>
    /// 识别结果
    /// </summary>
    public ConceptRecognitionResult? RecognitionResult { get; set; }
    
    /// <summary>
    /// 相关概念
    /// </summary>
    public IConcept? Concept { get; set; }
    
    /// <summary>
    /// 记忆ID
    /// </summary>
    public string? MemoryId { get; set; }
    
    /// <summary>
    /// 情绪状态
    /// </summary>
    public EmotionalState? EmotionalState { get; set; }
}

/// <summary>
/// 概念记忆
/// </summary>
public class ConceptMemory
{
    public string ConceptId { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public SensoryType InputType { get; set; }
    public DateTime Timestamp { get; set; }
    public bool WasRecognized { get; set; }
    public double Confidence { get; set; }
}

/// <summary>
/// 代理状态
/// </summary>
public class AgentStatus
{
    public string AgentId { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public int ConceptCount { get; set; }
    public EmotionalState? CurrentEmotion { get; set; }
    public PersonalityTraits? Personality { get; set; }
}
