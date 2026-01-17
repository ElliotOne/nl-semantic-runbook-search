using Microsoft.Extensions.AI;
using System.Numerics.Tensors;

namespace SemanticRunbookSearch;

public sealed class SemanticSearchEngine
{
    private readonly List<(KnowledgeDocument Doc, Embedding<float> Embedding)> _index;

    public SemanticSearchEngine(
        IEnumerable<KnowledgeDocument> documents,
        OllamaEmbeddingGenerator embeddingGenerator)
    {
        _index = documents
            .Select(d => (
                d,
                embeddingGenerator.GenerateEmbeddingAsync(d.Body).Result))
            .ToList();
    }

    public IEnumerable<(KnowledgeDocument Doc, float Score)> Search(
        Embedding<float> queryEmbedding,
        int topK = 3)
    {
        return _index
            .Select(entry => (
                entry.Doc,
                Score: TensorPrimitives.CosineSimilarity(
                    entry.Embedding.Vector.Span,
                    queryEmbedding.Vector.Span)))
            .OrderByDescending(x => x.Score)
            .Take(topK);
    }
}
