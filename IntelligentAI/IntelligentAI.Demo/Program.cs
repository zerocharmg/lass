using IntelligentAI.Core;
using IntelligentAI.Perception;
using IntelligentAI.Concept;
using IntelligentAI.Memory;
using IntelligentAI.Emotion;

namespace IntelligentAI.Demo;

/// <summary>
/// 智能AI系统演示程序
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("======================================");
        Console.WriteLine("    智能AI系统 - 演示程序");
        Console.WriteLine("======================================\n");
        
        // 创建AI代理
        var agent = CreateAIAgent();
        
        Console.WriteLine($"AI代理已创建 (ID: {agent.Id.Substring(0, 8)}...)");
        Console.WriteLine($"个性特质:");
        PrintPersonality(agent.EmotionSystem.Personality);
        Console.WriteLine();
        
        // 演示场景
        DemoScenario1_VisualLearning(agent);
        Console.WriteLine("\n" + new string('-', 60) + "\n");
        
        DemoScenario2_AudioLearning(agent);
        Console.WriteLine("\n" + new string('-', 60) + "\n");
        
        DemoScenario3_ConceptRecognition(agent);
        Console.WriteLine("\n" + new string('-', 60) + "\n");
        
        DemoScenario4_ConceptDistinction(agent);
        Console.WriteLine("\n" + new string('-', 60) + "\n");
        
        DemoScenario5_MemoryAndReflection(agent);
        Console.WriteLine("\n" + new string('-', 60) + "\n");
        
        DemoScenario6_EmotionDynamics(agent);
        
        Console.WriteLine("\n======================================");
        Console.WriteLine("    演示完成！");
        Console.WriteLine("======================================");
    }
    
    /// <summary>
    /// 创建AI代理
    /// </summary>
    static IntelligentAIAgent CreateAIAgent()
    {
        // 创建个性特质（稍微偏向开放和外向）
        var personality = new PersonalityTraits
        {
            Openness = 0.7,
            Conscientiousness = 0.6,
            Extraversion = 0.6,
            Agreeableness = 0.7,
            Neuroticism = 0.3
        };
        
        // 创建各个子系统
        var conceptLearning = new ConceptLearningSystem(featureVectorSize: 128, recognitionThreshold: 0.65);
        var memorySystem = new MemorySystem(shortTermCapacity: 20, workingMemoryCapacity: 7);
        var emotionSystem = new EmotionSystem(personality, maxHistorySize: 100, emotionDecayRate: 0.05);
        
        return new IntelligentAIAgent(conceptLearning, memorySystem, emotionSystem);
    }
    
    /// <summary>
    /// 场景1: 视觉学习
    /// </summary>
    static void DemoScenario1_VisualLearning(IntelligentAIAgent agent)
    {
        Console.WriteLine("【场景1】视觉学习 - 学习\"手\"的概念");
        Console.WriteLine();
        
        // 模拟不同的手的图像（不同颜色、不同手指数量）
        var hand1 = CreateMockVisualInput("红色的手，5个手指", 100, 100);
        var hand2 = CreateMockVisualInput("蓝色的手，5个手指", 100, 100);
        var hand3 = CreateMockVisualInput("黄色的手，4个手指", 100, 100);
        
        Console.WriteLine("输入1: 红色的手，5个手指");
        var response1 = agent.ProcessInput(hand1, "手");
        PrintResponse(response1);
        
        Console.WriteLine("\n输入2: 蓝色的手，5个手指");
        var response2 = agent.ProcessInput(hand2);
        PrintResponse(response2);
        
        Console.WriteLine("\n输入3: 黄色的手，4个手指");
        var response3 = agent.ProcessInput(hand3);
        PrintResponse(response3);
        
        Console.WriteLine($"\n概念\"手\"已学习 {response3.Concept?.InstanceCount} 个实例");
    }
    
    /// <summary>
    /// 场景2: 听觉学习
    /// </summary>
    static void DemoScenario2_AudioLearning(IntelligentAIAgent agent)
    {
        Console.WriteLine("【场景2】听觉学习 - 学习\"音乐\"的概念");
        Console.WriteLine();
        
        // 模拟不同的音乐声音
        var music1 = CreateMockAudioInput("快节奏音乐", 44100);
        var music2 = CreateMockAudioInput("慢节奏音乐", 44100);
        var music3 = CreateMockAudioInput("中等节奏音乐", 44100);
        
        Console.WriteLine("输入1: 快节奏音乐");
        var response1 = agent.ProcessInput(music1, "音乐");
        PrintResponse(response1);
        
        Console.WriteLine("\n输入2: 慢节奏音乐");
        var response2 = agent.ProcessInput(music2);
        PrintResponse(response2);
        
        Console.WriteLine("\n输入3: 中等节奏音乐");
        var response3 = agent.ProcessInput(music3);
        PrintResponse(response3);
    }
    
    /// <summary>
    /// 场景3: 概念识别
    /// </summary>
    static void DemoScenario3_ConceptRecognition(IntelligentAIAgent agent)
    {
        Console.WriteLine("【场景3】概念识别 - 识别已学习的概念");
        Console.WriteLine();
        
        // 创建与之前相似的输入
        var similarHand = CreateMockVisualInput("绿色的手，5个手指", 100, 100);
        var similarMusic = CreateMockAudioInput("快节奏音乐", 44100);
        
        Console.WriteLine("输入: 绿色的手，5个手指 (新的颜色)");
        var response1 = agent.ProcessInput(similarHand);
        PrintResponse(response1);
        
        if (response1.RecognitionResult != null && response1.RecognitionResult.Candidates.Count > 0)
        {
            Console.WriteLine("\n候选概念:");
            foreach (var (concept, similarity) in response1.RecognitionResult.Candidates.Take(3))
            {
                Console.WriteLine($"  - {concept.Name}: 相似度 {similarity:F3}");
            }
        }
        
        Console.WriteLine("\n输入: 快节奏音乐 (相似的音频)");
        var response2 = agent.ProcessInput(similarMusic);
        PrintResponse(response2);
    }
    
    /// <summary>
    /// 场景4: 概念区分
    /// </summary>
    static void DemoScenario4_ConceptDistinction(IntelligentAIAgent agent)
    {
        Console.WriteLine("【场景4】概念区分 - 区分不同的概念");
        Console.WriteLine();
        
        var concepts = agent.ConceptLearning.Concepts.ToList();
        
        if (concepts.Count >= 2)
        {
            var discriminator = new ConceptDiscriminator(agent.ConceptLearning, distinctionThreshold: 0.3);
            
            Console.WriteLine($"分析概念: \"{concepts[0].Name}\" vs \"{concepts[1].Name}\"");
            var result = discriminator.DistinguishConcepts(concepts[0], concepts[1]);
            
            Console.WriteLine($"  相似度: {result.Similarity:F3}");
            Console.WriteLine($"  是否可区分: {(result.AreDistinct ? "是" : "否")}");
            Console.WriteLine($"  区分置信度: {result.DistinctionConfidence:F3}");
            
            if (result.DistinguishingFeatures.Count > 0)
            {
                Console.WriteLine($"  主要区别特征 (前3个):");
                foreach (var feature in result.DistinguishingFeatures.Take(3))
                {
                    Console.WriteLine($"    特征{feature.FeatureIndex}: 差异 {feature.Difference:F3}");
                }
            }
        }
        else
        {
            Console.WriteLine("概念数量不足，无法进行区分演示");
        }
    }
    
    /// <summary>
    /// 场景5: 记忆和反思
    /// </summary>
    static void DemoScenario5_MemoryAndReflection(IntelligentAIAgent agent)
    {
        Console.WriteLine("【场景5】记忆和反思");
        Console.WriteLine();
        
        // 巩固记忆
        Console.WriteLine("执行记忆巩固...");
        agent.ConsolidateMemories();
        
        // 获取最近的记忆
        Console.WriteLine("\n最近的5个记忆:");
        var recentMemories = agent.MemorySystem.GetRecentMemories(5).ToList();
        for (int i = 0; i < recentMemories.Count; i++)
        {
            var memory = recentMemories[i];
            Console.WriteLine($"  {i + 1}. 类型: {memory.Type}, 重要性: {memory.Importance:F2}, " +
                            $"访问次数: {memory.AccessCount}");
            
            if (memory.Content is ConceptMemory cm)
            {
                Console.WriteLine($"     概念: {cm.ConceptName}, " +
                                $"识别: {(cm.WasRecognized ? "是" : "否")}");
            }
        }
        
        // 执行反思
        Console.WriteLine("\n执行经验反思 (过去5分钟)...");
        var reflection = agent.PerformReflection(TimeSpan.FromMinutes(5));
        
        Console.WriteLine($"  时间段: {reflection.StartTime:HH:mm:ss} - {reflection.EndTime:HH:mm:ss}");
        Console.WriteLine($"  关键记忆数量: {reflection.KeyMemories.Count}");
        
        if (reflection.Insights.Count > 0)
        {
            Console.WriteLine("  见解:");
            foreach (var insight in reflection.Insights)
            {
                Console.WriteLine($"    - {insight}");
            }
        }
        
        if (reflection.EmotionalSummary != null)
        {
            Console.WriteLine($"  情绪总结: {reflection.EmotionalSummary.Name}");
            Console.WriteLine($"    效价: {reflection.EmotionalSummary.Valence:F2}, " +
                            $"唤醒度: {reflection.EmotionalSummary.Arousal:F2}");
        }
    }
    
    /// <summary>
    /// 场景6: 情绪动态
    /// </summary>
    static void DemoScenario6_EmotionDynamics(IntelligentAIAgent agent)
    {
        Console.WriteLine("【场景6】情绪动态 - 观察情绪变化");
        Console.WriteLine();
        
        Console.WriteLine("初始情绪状态:");
        PrintEmotionalState(agent.EmotionSystem.CurrentState);
        
        // 模拟一系列刺激
        Console.WriteLine("\n施加正面刺激 (成功识别概念)...");
        var positiveStimulus = EmotionSystem.CreateStimulus(
            StimulusType.ConceptRecognized,
            intensity: 0.8
        );
        agent.EmotionSystem.UpdateEmotion(positiveStimulus);
        PrintEmotionalState(agent.EmotionSystem.CurrentState);
        
        Console.WriteLine("\n施加负面刺激 (识别失败)...");
        var negativeStimulus = EmotionSystem.CreateStimulus(
            StimulusType.ConceptRecognitionFailed,
            intensity: 0.6
        );
        agent.EmotionSystem.UpdateEmotion(negativeStimulus);
        PrintEmotionalState(agent.EmotionSystem.CurrentState);
        
        Console.WriteLine("\n施加学习刺激 (学习新概念)...");
        var learningStimulus = EmotionSystem.CreateStimulus(
            StimulusType.NewConceptLearned,
            intensity: 0.7
        );
        agent.EmotionSystem.UpdateEmotion(learningStimulus);
        PrintEmotionalState(agent.EmotionSystem.CurrentState);
        
        // 情绪趋势分析
        if (agent.EmotionSystem is EmotionSystem es)
        {
            Console.WriteLine("\n情绪趋势分析:");
            var trend = es.AnalyzeTrend(windowSize: 5);
            Console.WriteLine($"  趋势: {trend.Trend}");
            Console.WriteLine($"  平均效价: {trend.AverageValence:F2}");
            Console.WriteLine($"  平均唤醒度: {trend.AverageArousal:F2}");
            Console.WriteLine($"  平均强度: {trend.AverageIntensity:F2}");
        }
    }
    
    /// <summary>
    /// 创建模拟的视觉输入
    /// </summary>
    static VisualInput CreateMockVisualInput(string description, int width, int height)
    {
        // 创建模拟图像数据
        var random = new Random(description.GetHashCode());
        var imageData = new byte[width * height * 3]; // RGB
        random.NextBytes(imageData);
        
        return new VisualInput(imageData, width, height, 3);
    }
    
    /// <summary>
    /// 创建模拟的音频输入
    /// </summary>
    static AuditoryInput CreateMockAudioInput(string description, int sampleRate)
    {
        // 创建模拟音频数据
        var random = new Random(description.GetHashCode());
        var audioData = new byte[sampleRate * 2]; // 1秒，16位
        random.NextBytes(audioData);
        
        return new AuditoryInput(audioData, sampleRate, 1, 16);
    }
    
    /// <summary>
    /// 打印响应
    /// </summary>
    static void PrintResponse(AgentResponse response)
    {
        Console.WriteLine($"  动作: {response.Action}");
        Console.WriteLine($"  消息: {response.Message}");
        
        if (response.EmotionalState != null)
        {
            Console.WriteLine($"  情绪: {response.EmotionalState.Name} " +
                            $"(强度: {response.EmotionalState.Intensity:F2})");
        }
    }
    
    /// <summary>
    /// 打印情绪状态
    /// </summary>
    static void PrintEmotionalState(EmotionalState state)
    {
        Console.WriteLine($"  情绪: {state.Name}");
        Console.WriteLine($"  强度: {state.Intensity:F2}");
        Console.WriteLine($"  效价: {state.Valence:F2} (正面/负面)");
        Console.WriteLine($"  唤醒度: {state.Arousal:F2}");
    }
    
    /// <summary>
    /// 打印个性特质
    /// </summary>
    static void PrintPersonality(PersonalityTraits personality)
    {
        Console.WriteLine($"  开放性: {personality.Openness:F2}");
        Console.WriteLine($"  尽责性: {personality.Conscientiousness:F2}");
        Console.WriteLine($"  外向性: {personality.Extraversion:F2}");
        Console.WriteLine($"  宜人性: {personality.Agreeableness:F2}");
        Console.WriteLine($"  神经质: {personality.Neuroticism:F2}");
    }
}
