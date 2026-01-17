using SemanticRunbookSearch;

Console.WriteLine("=== Semantic Runbook Search ===");

// Internal engineering knowledge base
var documents = new[]
{
    new KnowledgeDocument(
        "INC-101",
        "Redis Outage – Cache Saturation",
        "The Redis cluster became unavailable due to memory exhaustion. "
        + "Eviction was disabled, causing requests to fail. "
        + "Resolution involved increasing memory limits and enabling LRU eviction."
    ),
    new KnowledgeDocument(
        "RUN-201",
        "Database Connection Pool Runbook",
        "If the application experiences slowdowns, check the database connection pool. "
        + "A saturated pool can block incoming requests. "
        + "Increase pool size or investigate connection leaks."
    ),
    new KnowledgeDocument(
        "INC-305",
        "High CPU Usage on API Nodes",
        "API servers showed sustained high CPU usage due to inefficient JSON serialization. "
        + "Optimizing serialization and caching responses resolved the issue."
    ),
    new KnowledgeDocument(
        "RUN-404",
        "Kubernetes Pod Restart Troubleshooting",
        "Repeated pod restarts are often caused by failing health checks or insufficient memory limits. "
        + "Inspect logs and adjust resource requests and limits."
    )
};

// Embedding generator
var embeddingGenerator =
    new OllamaEmbeddingGenerator(new Uri("http://localhost:11434"));

// Build index
Console.WriteLine("Indexing engineering documents...");

var searchEngine = new SemanticSearchEngine(documents, embeddingGenerator);
Console.WriteLine("Index ready.");

while (true)
{
    Console.WriteLine("\nDescribe the problem you're investigating (press Enter to exit):");
    var query = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(query))
        break;

    var queryEmbedding = await embeddingGenerator.GenerateEmbeddingAsync(query);

    var results = searchEngine.Search(queryEmbedding);

    Console.WriteLine("\nMost relevant documents:");
    foreach (var (doc, score) in results)
    {
        Console.WriteLine($"• {doc.Title}  (score: {score:F3})");
    }
}
