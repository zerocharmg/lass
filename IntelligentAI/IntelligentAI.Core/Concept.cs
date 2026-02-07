namespace IntelligentAI.Core;

/// <summary>
/// 概念的基础实现
/// </summary>
public class Concept : IConcept
{
    public string Id { get; }
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime CreatedAt { get; }
    public DateTime LastUpdated { get; set; }
    public double[] FeatureVector { get; set; }
    public int InstanceCount { get; set; }
    
    /// <summary>
    /// 概念的示例列表
    /// </summary>
    public List<ConceptInstance> Instances { get; }
    
    public Concept(string name, int featureVectorSize = 128)
    {
        Id = Guid.NewGuid().ToString();
        Name = name;
        Description = string.Empty;
        CreatedAt = DateTime.UtcNow;
        LastUpdated = DateTime.UtcNow;
        FeatureVector = new double[featureVectorSize];
        InstanceCount = 0;
        Instances = new List<ConceptInstance>();
    }
    
    /// <summary>
    /// 计算与另一个概念的相似度（使用余弦相似度）
    /// </summary>
    public double CalculateSimilarity(IConcept other)
    {
        if (other.FeatureVector.Length != FeatureVector.Length)
        {
            throw new ArgumentException("特征向量维度不匹配");
        }
        
        double dotProduct = 0;
        double normA = 0;
        double normB = 0;
        
        for (int i = 0; i < FeatureVector.Length; i++)
        {
            dotProduct += FeatureVector[i] * other.FeatureVector[i];
            normA += FeatureVector[i] * FeatureVector[i];
            normB += other.FeatureVector[i] * other.FeatureVector[i];
        }
        
        if (normA == 0 || normB == 0)
        {
            return 0;
        }
        
        return dotProduct / (Math.Sqrt(normA) * Math.Sqrt(normB));
    }
    
    /// <summary>
    /// 从感官输入更新概念
    /// </summary>
    public void UpdateFromInput(ISensoryInput input)
    {
        var featureVector = input.GetFeatureVector();
        
        // 加权平均更新特征向量
        double weight = 1.0 / (InstanceCount + 1);
        for (int i = 0; i < Math.Min(FeatureVector.Length, featureVector.Length); i++)
        {
            FeatureVector[i] = (FeatureVector[i] * (1 - weight)) + (featureVector[i] * weight);
        }
        
        // 添加实例
        Instances.Add(new ConceptInstance
        {
            InputType = input.Type,
            Timestamp = input.Timestamp,
            FeatureVector = featureVector
        });
        
        InstanceCount++;
        LastUpdated = DateTime.UtcNow;
    }
}

/// <summary>
/// 概念实例 - 表示概念的具体示例
/// </summary>
public class ConceptInstance
{
    public SensoryType InputType { get; set; }
    public DateTime Timestamp { get; set; }
    public double[] FeatureVector { get; set; } = Array.Empty<double>();
}
