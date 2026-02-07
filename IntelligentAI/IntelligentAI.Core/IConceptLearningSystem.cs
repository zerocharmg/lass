namespace IntelligentAI.Core;

/// <summary>
/// 概念学习系统接口
/// </summary>
public interface IConceptLearningSystem
{
    /// <summary>
    /// 所有已学习的概念
    /// </summary>
    IReadOnlyList<IConcept> Concepts { get; }
    
    /// <summary>
    /// 从感官输入学习新概念
    /// </summary>
    IConcept LearnFromInput(ISensoryInput input, string? conceptName = null);
    
    /// <summary>
    /// 识别输入对应的概念
    /// </summary>
    ConceptRecognitionResult RecognizeConcept(ISensoryInput input);
    
    /// <summary>
    /// 获取概念
    /// </summary>
    IConcept? GetConcept(string conceptId);
    
    /// <summary>
    /// 查找相似的概念
    /// </summary>
    IEnumerable<(IConcept Concept, double Similarity)> FindSimilarConcepts(
        IConcept concept, 
        int topK = 5);
    
    /// <summary>
    /// 合并相似的概念
    /// </summary>
    IConcept MergeConcepts(string conceptId1, string conceptId2);
    
    /// <summary>
    /// 删除概念
    /// </summary>
    bool RemoveConcept(string conceptId);
}

/// <summary>
/// 概念识别结果
/// </summary>
public class ConceptRecognitionResult
{
    /// <summary>
    /// 是否识别成功
    /// </summary>
    public bool IsRecognized { get; set; }
    
    /// <summary>
    /// 识别到的概念
    /// </summary>
    public IConcept? RecognizedConcept { get; set; }
    
    /// <summary>
    /// 置信度（0-1）
    /// </summary>
    public double Confidence { get; set; }
    
    /// <summary>
    /// 候选概念列表（按相似度排序）
    /// </summary>
    public List<(IConcept Concept, double Similarity)> Candidates { get; set; } = new();
}
