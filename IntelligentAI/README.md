# 智能AI系统

一个用C# .NET 10实现的综合性智能AI系统，具备概念学习、多模态感知、抽象推理、情绪模拟和记忆机制等核心能力。

## 核心功能

### 1. 概念学习系统
- 从感官输入中学习新概念
- 自动识别已学习的概念
- 支持概念的增量学习和更新
- 计算概念之间的相似度

### 2. 多模态感知
- **视觉输入处理**：提取颜色、纹理、边缘等视觉特征
- **听觉输入处理**：提取能量、频谱、过零率等音频特征
- **多模态融合**：整合不同感官输入
- **感知历史记录**：跟踪和分析感知模式

### 3. 抽象推理能力
- 识别不同外观但相同概念的实例
- 例如：不同颜色、不同手指数量的手仍能识别为"手"的概念
- 分析输入与概念之间的变化
- 提供多个候选概念和置信度

### 4. 概念区分能力
- 区分不同的概念
- 计算概念间的相似度和区别特征
- 构建概念聚类
- 支持多概念的批量区分分析

### 5. 记忆机制
- **短期记忆**：容量有限，快速访问
- **工作记忆**：符合米勒定律（7±2项）
- **长期记忆**：持久存储重要信息
- **记忆巩固**：自动将重要短期记忆转化为长期记忆
- **记忆遗忘**：基于时间和重要性的衰减机制
- **经验反思**：分析过往记忆，生成见解

### 6. 情绪状态模拟
- **动态情绪系统**：基于效价-唤醒度二维模型
- **个性特质**：基于大五人格模型（开放性、尽责性、外向性、宜人性、神经质）
- **情绪影响**：个性影响情绪反应强度和方式
- **情绪衰减**：自动向基线状态回归
- **情绪历史追踪**：记录情绪变化轨迹
- **趋势分析**：识别情绪的改善、下降等趋势

## 项目结构

```
IntelligentAI/
├── IntelligentAI.Core/              # 核心接口和数据结构
│   ├── ISensoryInput.cs            # 感官输入接口
│   ├── IConcept.cs                 # 概念接口
│   ├── IMemory.cs                  # 记忆接口
│   ├── IEmotionSystem.cs           # 情绪系统接口
│   ├── IConceptLearningSystem.cs   # 概念学习系统接口
│   ├── IMemorySystem.cs            # 记忆系统接口
│   ├── Concept.cs                  # 概念实现
│   ├── Memory.cs                   # 记忆实现
│   └── IntelligentAIAgent.cs       # 智能AI代理主类
│
├── IntelligentAI.Perception/        # 感知模块
│   ├── VisualInput.cs              # 视觉输入处理
│   ├── AuditoryInput.cs            # 听觉输入处理
│   └── MultimodalPerception.cs     # 多模态感知系统
│
├── IntelligentAI.Concept/           # 概念学习模块
│   ├── ConceptLearningSystem.cs    # 概念学习系统实现
│   └── ConceptDiscriminator.cs     # 概念区分器
│
├── IntelligentAI.Memory/            # 记忆模块
│   └── MemorySystem.cs             # 记忆系统实现
│
├── IntelligentAI.Emotion/           # 情绪模块
│   └── EmotionSystem.cs            # 情绪系统实现
│
└── IntelligentAI.Demo/              # 演示程序
    └── Program.cs                   # 主程序
```

## 快速开始

### 前置要求
- .NET 10.0 SDK

### 编译项目

```bash
cd IntelligentAI
dotnet build
```

### 运行演示

```bash
cd IntelligentAI.Demo
dotnet run
```

## 使用示例

### 创建AI代理

```csharp
using IntelligentAI.Core;
using IntelligentAI.Concept;
using IntelligentAI.Memory;
using IntelligentAI.Emotion;

// 创建个性特质
var personality = new PersonalityTraits
{
    Openness = 0.7,
    Conscientiousness = 0.6,
    Extraversion = 0.6,
    Agreeableness = 0.7,
    Neuroticism = 0.3
};

// 创建子系统
var conceptLearning = new ConceptLearningSystem();
var memorySystem = new MemorySystem();
var emotionSystem = new EmotionSystem(personality);

// 创建AI代理
var agent = new IntelligentAIAgent(conceptLearning, memorySystem, emotionSystem);
```

### 学习和识别概念

```csharp
using IntelligentAI.Perception;

// 创建视觉输入
var imageData = LoadImageData("hand.jpg");
var visualInput = new VisualInput(imageData, 100, 100, 3);

// 学习新概念
var response = agent.ProcessInput(visualInput, "手");
Console.WriteLine(response.Message);
Console.WriteLine($"当前情绪: {response.EmotionalState?.Name}");

// 识别相似输入
var similarImageData = LoadImageData("hand2.jpg");
var similarInput = new VisualInput(similarImageData, 100, 100, 3);
var response2 = agent.ProcessInput(similarInput);

if (response2.RecognitionResult?.IsRecognized == true)
{
    Console.WriteLine($"识别为: {response2.Concept?.Name}");
    Console.WriteLine($"置信度: {response2.RecognitionResult.Confidence:F2}");
}
```

### 区分概念

```csharp
using IntelligentAI.Concept;

var discriminator = new ConceptDiscriminator(agent.ConceptLearning);
var concepts = agent.ConceptLearning.Concepts.ToList();

if (concepts.Count >= 2)
{
    var result = discriminator.DistinguishConcepts(concepts[0], concepts[1]);
    Console.WriteLine($"相似度: {result.Similarity:F3}");
    Console.WriteLine($"是否可区分: {result.AreDistinct}");
}
```

### 记忆和反思

```csharp
// 巩固记忆
agent.ConsolidateMemories();

// 获取重要记忆
var importantMemories = agent.MemorySystem.GetImportantMemories(5);

// 执行反思
var reflection = agent.PerformReflection(TimeSpan.FromHours(1));
Console.WriteLine($"关键记忆: {reflection.KeyMemories.Count}");
foreach (var insight in reflection.Insights)
{
    Console.WriteLine($"- {insight}");
}
```

### 情绪模拟

```csharp
// 创建情绪刺激
var stimulus = EmotionSystem.CreateStimulus(
    StimulusType.PositiveFeedback,
    intensity: 0.8
);

// 更新情绪
agent.EmotionSystem.UpdateEmotion(stimulus);

// 查看当前情绪
var emotion = agent.EmotionSystem.CurrentState;
Console.WriteLine($"情绪: {emotion.Name}");
Console.WriteLine($"效价: {emotion.Valence:F2}");
Console.WriteLine($"唤醒度: {emotion.Arousal:F2}");
```

## 技术特点

### 特征提取
- **视觉特征**：颜色直方图、纹理梯度、边缘检测
- **音频特征**：能量特征、过零率、频谱质心、频带能量

### 相似度计算
- 使用余弦相似度计算概念间的相似性
- 支持多维特征向量比较

### 记忆衰减模型
- 指数衰减：基于时间的自然遗忘
- 访问强化：频繁访问的记忆更持久
- 重要性权重：高重要性记忆优先保留

### 情绪模型
- Russell的情绪环形模型（效价-唤醒度）
- 大五人格特质影响情绪反应
- 自动情绪调节和基线回归

## 演示场景

演示程序包含6个场景：

1. **视觉学习**：学习不同颜色、不同手指数量的"手"概念
2. **听觉学习**：学习不同节奏的"音乐"概念
3. **概念识别**：识别已学习的概念并展示候选列表
4. **概念区分**：分析概念间的相似度和区别特征
5. **记忆和反思**：展示记忆巩固和经验反思功能
6. **情绪动态**：观察不同刺激下的情绪变化

## 扩展性

系统设计采用接口驱动，易于扩展：

- 添加新的感官输入类型（触觉、嗅觉等）
- 实现更复杂的特征提取算法
- 集成机器学习模型进行概念识别
- 扩展记忆类型和存储策略
- 自定义情绪模型和个性系统

## 许可证

MIT License

## 作者

智能AI系统开发团队
