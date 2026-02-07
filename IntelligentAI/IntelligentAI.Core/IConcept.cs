namespace IntelligentAI.Core;

/// <summary>
/// 概念接口 - 表示系统学习到的概念
/// </summary>
public interface IConcept
{
    /// <summary>
    /// 概念ID
    /// </summary>
    string Id { get; }
    
    /// <summary>
    /// 概念名称
    /// </summary>
    string Name { get; set; }
    
    /// <summary>
    /// 概念描述
    /// </summary>
    string Description { get; set; }
    
    /// <summary>
    /// 创建时间
    /// </summary>
    DateTime CreatedAt { get; }
    
    /// <summary>
    /// 最后更新时间
    /// </summary>
    DateTime LastUpdated { get; set; }
    
    /// <summary>
    /// 概念的特征向量（用于相似度计算）
    /// </summary>
    double[] FeatureVector { get; set; }
    
    /// <summary>
    /// 概念实例的数量
    /// </summary>
    int InstanceCount { get; set; }
    
    /// <summary>
    /// 计算与另一个概念的相似度
    /// </summary>
    double CalculateSimilarity(IConcept other);
    
    /// <summary>
    /// 从感官输入更新概念
    /// </summary>
    void UpdateFromInput(ISensoryInput input);
}
