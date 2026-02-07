using IntelligentAI.Core;

namespace IntelligentAI.Concept;

/// <summary>
/// 概念学习系统实现 - 从感官输入中学习和识别概念
/// </summary>
public class ConceptLearningSystem : IConceptLearningSystem
{
    private readonly Dictionary<string, IConcept> _concepts;
    private readonly double _recognitionThreshold;
    private readonly int _featureVectorSize;
    
    public IReadOnlyList<IConcept> Concepts => _concepts.Values.ToList();
    
    public ConceptLearningSystem(int featureVectorSize = 128, double recognitionThreshold = 0.7)
    {
        _concepts = new Dictionary<string, IConcept>();
        _featureVectorSize = featureVectorSize;
        _recognitionThreshold = recognitionThreshold;
    }
    
    /// <summary>
    /// 从感官输入学习新概念
    /// </summary>
    public IConcept LearnFromInput(ISensoryInput input, string? conceptName = null)
    {
        if (input == null)
        {
            throw new ArgumentNullException(nameof(input));
        }
        
        // 首先尝试识别是否是已知概念
        var recognitionResult = RecognizeConcept(input);
        
        if (recognitionResult.IsRecognized && recognitionResult.RecognizedConcept != null)
        {
            // 更新已有概念
            recognitionResult.RecognizedConcept.UpdateFromInput(input);
            return recognitionResult.RecognizedConcept;
        }
        
        // 创建新概念
        var newConcept = new Core.Concept(
            conceptName ?? $"概念_{_concepts.Count + 1}",
            _featureVectorSize
        );
        
        newConcept.UpdateFromInput(input);
        _concepts[newConcept.Id] = newConcept;
        
        return newConcept;
    }
    
    /// <summary>
    /// 识别输入对应的概念
    /// </summary>
    public ConceptRecognitionResult RecognizeConcept(ISensoryInput input)
    {
        if (input == null)
        {
            throw new ArgumentNullException(nameof(input));
        }
        
        var result = new ConceptRecognitionResult
        {
            IsRecognized = false,
            Confidence = 0
        };
        
        if (_concepts.Count == 0)
        {
            return result;
        }
        
        // 创建临时概念用于比较
        var tempConcept = new Core.Concept("temp", _featureVectorSize);
        var featureVector = input.GetFeatureVector();
        
        // 确保特征向量大小一致
        if (featureVector.Length != _featureVectorSize)
        {
            var resizedVector = new double[_featureVectorSize];
            Array.Copy(featureVector, resizedVector, Math.Min(featureVector.Length, _featureVectorSize));
            featureVector = resizedVector;
        }
        
        tempConcept.FeatureVector = featureVector;
        
        // 计算与所有概念的相似度
        var similarities = new List<(IConcept Concept, double Similarity)>();
        
        foreach (var concept in _concepts.Values)
        {
            try
            {
                double similarity = tempConcept.CalculateSimilarity(concept);
                similarities.Add((concept, similarity));
            }
            catch (Exception)
            {
                // 如果计算失败，跳过这个概念
                continue;
            }
        }
        
        // 按相似度排序
        similarities = similarities.OrderByDescending(s => s.Similarity).ToList();
        result.Candidates = similarities;
        
        // 检查最高相似度是否超过阈值
        if (similarities.Count > 0 && similarities[0].Similarity >= _recognitionThreshold)
        {
            result.IsRecognized = true;
            result.RecognizedConcept = similarities[0].Concept;
            result.Confidence = similarities[0].Similarity;
        }
        
        return result;
    }
    
    /// <summary>
    /// 获取概念
    /// </summary>
    public IConcept? GetConcept(string conceptId)
    {
        return _concepts.TryGetValue(conceptId, out var concept) ? concept : null;
    }
    
    /// <summary>
    /// 查找相似的概念
    /// </summary>
    public IEnumerable<(IConcept Concept, double Similarity)> FindSimilarConcepts(
        IConcept concept, 
        int topK = 5)
    {
        if (concept == null)
        {
            throw new ArgumentNullException(nameof(concept));
        }
        
        var similarities = new List<(IConcept Concept, double Similarity)>();
        
        foreach (var existingConcept in _concepts.Values)
        {
            // 跳过自己
            if (existingConcept.Id == concept.Id)
            {
                continue;
            }
            
            try
            {
                double similarity = concept.CalculateSimilarity(existingConcept);
                similarities.Add((existingConcept, similarity));
            }
            catch (Exception)
            {
                continue;
            }
        }
        
        return similarities
            .OrderByDescending(s => s.Similarity)
            .Take(topK);
    }
    
    /// <summary>
    /// 合并相似的概念
    /// </summary>
    public IConcept MergeConcepts(string conceptId1, string conceptId2)
    {
        var concept1 = GetConcept(conceptId1);
        var concept2 = GetConcept(conceptId2);
        
        if (concept1 == null || concept2 == null)
        {
            throw new ArgumentException("找不到指定的概念");
        }
        
        // 创建合并后的概念
        var mergedConcept = new Core.Concept(
            $"{concept1.Name}+{concept2.Name}",
            _featureVectorSize
        );
        
        // 合并特征向量（加权平均）
        int totalInstances = concept1.InstanceCount + concept2.InstanceCount;
        double weight1 = (double)concept1.InstanceCount / totalInstances;
        double weight2 = (double)concept2.InstanceCount / totalInstances;
        
        for (int i = 0; i < _featureVectorSize; i++)
        {
            mergedConcept.FeatureVector[i] = 
                (concept1.FeatureVector[i] * weight1) + 
                (concept2.FeatureVector[i] * weight2);
        }
        
        // 合并实例
        if (concept1 is Core.Concept c1 && concept2 is Core.Concept c2)
        {
            mergedConcept.Instances.AddRange(c1.Instances);
            mergedConcept.Instances.AddRange(c2.Instances);
        }
        
        mergedConcept.InstanceCount = totalInstances;
        mergedConcept.Description = $"合并自: {concept1.Name} 和 {concept2.Name}";
        
        // 删除原概念，添加新概念
        _concepts.Remove(conceptId1);
        _concepts.Remove(conceptId2);
        _concepts[mergedConcept.Id] = mergedConcept;
        
        return mergedConcept;
    }
    
    /// <summary>
    /// 删除概念
    /// </summary>
    public bool RemoveConcept(string conceptId)
    {
        return _concepts.Remove(conceptId);
    }
    
    /// <summary>
    /// 执行抽象推理 - 识别不同外观但相同概念的实例
    /// </summary>
    public AbstractReasoningResult PerformAbstractReasoning(ISensoryInput input)
    {
        var result = new AbstractReasoningResult
        {
            Input = input,
            Timestamp = DateTime.UtcNow
        };
        
        // 识别概念
        var recognition = RecognizeConcept(input);
        
        if (recognition.IsRecognized && recognition.RecognizedConcept != null)
        {
            result.IsAbstractMatch = true;
            result.MatchedConcept = recognition.RecognizedConcept;
            result.Confidence = recognition.Confidence;
            
            // 分析变化
            result.Variations = AnalyzeVariations(input, recognition.RecognizedConcept);
        }
        else if (recognition.Candidates.Count > 0)
        {
            // 即使没有强匹配，也记录最相似的概念
            var bestMatch = recognition.Candidates[0];
            result.PossibleMatches = recognition.Candidates.Take(3).ToList();
        }
        
        return result;
    }
    
    /// <summary>
    /// 分析输入与概念之间的变化
    /// </summary>
    private List<string> AnalyzeVariations(ISensoryInput input, IConcept concept)
    {
        var variations = new List<string>();
        
        // 分析输入类型
        if (concept is Core.Concept c && c.Instances.Count > 0)
        {
            // 检查输入类型是否不同
            var existingTypes = c.Instances.Select(i => i.InputType).Distinct().ToList();
            if (!existingTypes.Contains(input.Type))
            {
                variations.Add($"新的感知类型: {input.Type}");
            }
            
            // 分析特征向量差异
            var inputFeatures = input.GetFeatureVector();
            var avgDifference = 0.0;
            
            for (int i = 0; i < Math.Min(inputFeatures.Length, concept.FeatureVector.Length); i++)
            {
                avgDifference += Math.Abs(inputFeatures[i] - concept.FeatureVector[i]);
            }
            
            avgDifference /= Math.Min(inputFeatures.Length, concept.FeatureVector.Length);
            
            if (avgDifference > 0.1)
            {
                variations.Add($"特征差异: {avgDifference:F3}");
            }
        }
        
        return variations;
    }
}

/// <summary>
/// 抽象推理结果
/// </summary>
public class AbstractReasoningResult
{
    /// <summary>
    /// 输入
    /// </summary>
    public ISensoryInput? Input { get; set; }
    
    /// <summary>
    /// 时间戳
    /// </summary>
    public DateTime Timestamp { get; set; }
    
    /// <summary>
    /// 是否找到抽象匹配
    /// </summary>
    public bool IsAbstractMatch { get; set; }
    
    /// <summary>
    /// 匹配的概念
    /// </summary>
    public IConcept? MatchedConcept { get; set; }
    
    /// <summary>
    /// 置信度
    /// </summary>
    public double Confidence { get; set; }
    
    /// <summary>
    /// 识别到的变化列表
    /// </summary>
    public List<string> Variations { get; set; } = new();
    
    /// <summary>
    /// 可能的匹配列表
    /// </summary>
    public List<(IConcept Concept, double Similarity)> PossibleMatches { get; set; } = new();
}
