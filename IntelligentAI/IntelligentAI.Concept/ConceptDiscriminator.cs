using IntelligentAI.Core;

namespace IntelligentAI.Concept;

/// <summary>
/// 概念区分器 - 用于区分不同的概念
/// </summary>
public class ConceptDiscriminator
{
    private readonly IConceptLearningSystem _learningSystem;
    private readonly double _distinctionThreshold;
    
    public ConceptDiscriminator(IConceptLearningSystem learningSystem, double distinctionThreshold = 0.3)
    {
        _learningSystem = learningSystem ?? throw new ArgumentNullException(nameof(learningSystem));
        _distinctionThreshold = distinctionThreshold;
    }
    
    /// <summary>
    /// 区分两个概念
    /// </summary>
    public ConceptDistinctionResult DistinguishConcepts(IConcept concept1, IConcept concept2)
    {
        if (concept1 == null || concept2 == null)
        {
            throw new ArgumentNullException("概念不能为空");
        }
        
        var result = new ConceptDistinctionResult
        {
            Concept1 = concept1,
            Concept2 = concept2,
            Timestamp = DateTime.UtcNow
        };
        
        // 计算相似度
        double similarity = concept1.CalculateSimilarity(concept2);
        result.Similarity = similarity;
        
        // 判断是否可区分
        result.AreDistinct = similarity < _distinctionThreshold;
        
        // 分析区别特征
        result.DistinguishingFeatures = AnalyzeDistinguishingFeatures(concept1, concept2);
        
        // 计算区分置信度
        result.DistinctionConfidence = CalculateDistinctionConfidence(similarity);
        
        return result;
    }
    
    /// <summary>
    /// 区分一组概念
    /// </summary>
    public MultiConceptDistinctionResult DistinguishMultipleConcepts(params IConcept[] concepts)
    {
        if (concepts == null || concepts.Length < 2)
        {
            throw new ArgumentException("至少需要两个概念", nameof(concepts));
        }
        
        var result = new MultiConceptDistinctionResult
        {
            Concepts = concepts.ToList(),
            Timestamp = DateTime.UtcNow
        };
        
        // 计算所有概念对之间的相似度
        var pairwiseDistinctions = new List<ConceptDistinctionResult>();
        
        for (int i = 0; i < concepts.Length; i++)
        {
            for (int j = i + 1; j < concepts.Length; j++)
            {
                var distinction = DistinguishConcepts(concepts[i], concepts[j]);
                pairwiseDistinctions.Add(distinction);
            }
        }
        
        result.PairwiseDistinctions = pairwiseDistinctions;
        
        // 判断整体可区分性
        result.AllDistinct = pairwiseDistinctions.All(d => d.AreDistinct);
        
        // 计算平均相似度
        result.AverageSimilarity = pairwiseDistinctions.Average(d => d.Similarity);
        
        // 找出最相似的概念对
        var mostSimilarPair = pairwiseDistinctions.OrderByDescending(d => d.Similarity).First();
        result.MostSimilarPair = (mostSimilarPair.Concept1, mostSimilarPair.Concept2);
        result.MaxSimilarity = mostSimilarPair.Similarity;
        
        return result;
    }
    
    /// <summary>
    /// 根据输入区分概念
    /// </summary>
    public ConceptDistinctionResult DistinguishByInput(ISensoryInput input1, ISensoryInput input2)
    {
        if (input1 == null || input2 == null)
        {
            throw new ArgumentNullException("输入不能为空");
        }
        
        // 创建临时概念
        var tempConcept1 = new Core.Concept("临时1", 128);
        var tempConcept2 = new Core.Concept("临时2", 128);
        
        tempConcept1.UpdateFromInput(input1);
        tempConcept2.UpdateFromInput(input2);
        
        return DistinguishConcepts(tempConcept1, tempConcept2);
    }
    
    /// <summary>
    /// 分析区别特征
    /// </summary>
    private List<FeatureDifference> AnalyzeDistinguishingFeatures(IConcept concept1, IConcept concept2)
    {
        var differences = new List<FeatureDifference>();
        
        int featureCount = Math.Min(concept1.FeatureVector.Length, concept2.FeatureVector.Length);
        
        for (int i = 0; i < featureCount; i++)
        {
            double diff = Math.Abs(concept1.FeatureVector[i] - concept2.FeatureVector[i]);
            
            // 只记录显著差异
            if (diff > 0.1)
            {
                differences.Add(new FeatureDifference
                {
                    FeatureIndex = i,
                    Difference = diff,
                    Concept1Value = concept1.FeatureVector[i],
                    Concept2Value = concept2.FeatureVector[i]
                });
            }
        }
        
        // 按差异大小排序
        return differences.OrderByDescending(d => d.Difference).ToList();
    }
    
    /// <summary>
    /// 计算区分置信度
    /// </summary>
    private double CalculateDistinctionConfidence(double similarity)
    {
        // 相似度越低，区分置信度越高
        if (similarity >= _distinctionThreshold)
        {
            // 不够区分
            return 0.0;
        }
        
        // 线性映射：相似度0 -> 置信度1，相似度threshold -> 置信度0
        return 1.0 - (similarity / _distinctionThreshold);
    }
    
    /// <summary>
    /// 构建概念聚类
    /// </summary>
    public List<ConceptCluster> BuildConceptClusters(double clusterThreshold = 0.7)
    {
        var clusters = new List<ConceptCluster>();
        var allConcepts = _learningSystem.Concepts.ToList();
        var processed = new HashSet<string>();
        
        foreach (var concept in allConcepts)
        {
            if (processed.Contains(concept.Id))
            {
                continue;
            }
            
            var cluster = new ConceptCluster
            {
                CentralConcept = concept
            };
            
            cluster.Members.Add(concept);
            processed.Add(concept.Id);
            
            // 找到相似的概念
            var similarConcepts = _learningSystem.FindSimilarConcepts(concept, allConcepts.Count)
                .Where(s => s.Similarity >= clusterThreshold && !processed.Contains(s.Concept.Id))
                .ToList();
            
            foreach (var (similarConcept, similarity) in similarConcepts)
            {
                cluster.Members.Add(similarConcept);
                cluster.MemberSimilarities[similarConcept.Id] = similarity;
                processed.Add(similarConcept.Id);
            }
            
            clusters.Add(cluster);
        }
        
        return clusters;
    }
}

/// <summary>
/// 概念区分结果
/// </summary>
public class ConceptDistinctionResult
{
    /// <summary>
    /// 概念1
    /// </summary>
    public IConcept? Concept1 { get; set; }
    
    /// <summary>
    /// 概念2
    /// </summary>
    public IConcept? Concept2 { get; set; }
    
    /// <summary>
    /// 时间戳
    /// </summary>
    public DateTime Timestamp { get; set; }
    
    /// <summary>
    /// 相似度
    /// </summary>
    public double Similarity { get; set; }
    
    /// <summary>
    /// 是否可区分
    /// </summary>
    public bool AreDistinct { get; set; }
    
    /// <summary>
    /// 区分置信度
    /// </summary>
    public double DistinctionConfidence { get; set; }
    
    /// <summary>
    /// 区别特征列表
    /// </summary>
    public List<FeatureDifference> DistinguishingFeatures { get; set; } = new();
}

/// <summary>
/// 多概念区分结果
/// </summary>
public class MultiConceptDistinctionResult
{
    /// <summary>
    /// 概念列表
    /// </summary>
    public List<IConcept> Concepts { get; set; } = new();
    
    /// <summary>
    /// 时间戳
    /// </summary>
    public DateTime Timestamp { get; set; }
    
    /// <summary>
    /// 所有概念是否都可区分
    /// </summary>
    public bool AllDistinct { get; set; }
    
    /// <summary>
    /// 平均相似度
    /// </summary>
    public double AverageSimilarity { get; set; }
    
    /// <summary>
    /// 最大相似度
    /// </summary>
    public double MaxSimilarity { get; set; }
    
    /// <summary>
    /// 最相似的概念对
    /// </summary>
    public (IConcept, IConcept)? MostSimilarPair { get; set; }
    
    /// <summary>
    /// 成对区分结果
    /// </summary>
    public List<ConceptDistinctionResult> PairwiseDistinctions { get; set; } = new();
}

/// <summary>
/// 特征差异
/// </summary>
public class FeatureDifference
{
    /// <summary>
    /// 特征索引
    /// </summary>
    public int FeatureIndex { get; set; }
    
    /// <summary>
    /// 差异值
    /// </summary>
    public double Difference { get; set; }
    
    /// <summary>
    /// 概念1的特征值
    /// </summary>
    public double Concept1Value { get; set; }
    
    /// <summary>
    /// 概念2的特征值
    /// </summary>
    public double Concept2Value { get; set; }
}

/// <summary>
/// 概念聚类
/// </summary>
public class ConceptCluster
{
    /// <summary>
    /// 中心概念
    /// </summary>
    public IConcept? CentralConcept { get; set; }
    
    /// <summary>
    /// 成员概念列表
    /// </summary>
    public List<IConcept> Members { get; set; } = new();
    
    /// <summary>
    /// 成员相似度映射
    /// </summary>
    public Dictionary<string, double> MemberSimilarities { get; set; } = new();
}
