using Microsoft.Extensions.AI;
using System.Text;
using System.Text.Json;

namespace SemanticRunbookSearch;

public sealed class OllamaEmbeddingGenerator : IEmbeddingGenerator
{
    private readonly HttpClient _http = new();
    private readonly Uri _baseUri;
    private readonly string _model;
    private bool _disposed;

    public OllamaEmbeddingGenerator(Uri baseUri, string model = "all-minilm")
    {
        _baseUri = baseUri;
        _model = model;
        _disposed = false;
    }

    public async Task<Embedding<float>> GenerateEmbeddingAsync(
        string input,
        CancellationToken cancellationToken = default)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(OllamaEmbeddingGenerator));

        var payload = new
        {
            model = _model,
            prompt = input
        };

        var response = await _http.PostAsync(
            new Uri(_baseUri, "/api/embeddings"),
            new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json"),
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        using var doc = JsonDocument.Parse(json);

        var vector = doc.RootElement
            .GetProperty("embedding")
            .EnumerateArray()
            .Select(x => x.GetSingle())
            .ToArray();

        return new Embedding<float>(vector);
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _http.Dispose();
            _disposed = true;
        }
    }

    public object? GetService(Type serviceType, object? serviceKey = null)
    {
        // This generator doesn't provide any additional services
        return null;
    }
}
