# nl-semantic-runbook-search

An educational example demonstrating semantic search over internal engineering knowledge using .NET 10 and Ollama embeddings.

This project shows how to query runbooks, incident reports, and engineering documentation using a local LLM for embeddings, returning the most relevant results based on meaning rather than keyword matching.

## Overview

Semantic Runbook Search allows engineering teams to quickly find contextually relevant knowledge:

- Converts documents and queries into vector embeddings.
- Compares semantic similarity using cosine similarity.
- Returns top-K relevant documents, even if keywords differ.

This project demonstrates:

- Building a console-based interactive search tool.
- Using Ollama locally to generate embeddings (all-minilm model).
- A minimal, readable semantic search engine in C#.
- Handling multiple internal knowledge documents efficiently.

## Prerequisites

- **.NET 10 SDK or later**  
  Download .NET 10

- **Ollama** installed and running locally  
  Ollama Installation

- Required Ollama model:
  ```bash
  ollama pull all-minilm
  ```
  Ollama API accessible at: http://localhost:11434

## Installation

Clone the repository:

```bash
git clone https://github.com/your-username/SemanticRunbookSearch.git
cd SemanticRunbookSearch
```

Restore NuGet packages:

```bash
dotnet restore
```

Build the project:

```bash
dotnet build
```

## Project Structure

```
.
├── KnowledgeDocument.cs         # Represents each runbook or incident document
├── OllamaEmbeddingGenerator.cs  # Embedding generator using Ollama API
├── SemanticSearchEngine.cs      # Core semantic search logic
├── Program.cs                   # Console interface & search loop
├── SemanticRunbookSearch.csproj # .NET 10 project file
└── README.md                    # Project documentation
```

## How It Works

### Indexing documents
Each document is converted into an embedding vector using Ollama.

### User query
You describe the problem or issue you are investigating.

### Query embedding
The input text is converted into a vector embedding.

### Similarity computation
Cosine similarity is calculated between the query embedding and each document embedding.

### Top-K results
The most relevant documents are returned and displayed with their semantic similarity scores.

## Running the Application

Start Ollama:

```bash
ollama serve
```

Run the console app:

```bash
dotnet run
```

Sample interaction:

```
=== Semantic Runbook Search ===
Indexing engineering documents...
Index ready.

Describe the problem you're investigating (press Enter to exit):
High CPU on API servers

Most relevant documents:
• High CPU Usage on API Nodes  (score: 0.801)
• Database Connection Pool Runbook  (score: 0.314)
• Kubernetes Pod Restart Troubleshooting  (score: 0.230)

Describe the problem you're investigating (press Enter to exit):
```

Press Enter with no input to exit.

## Key Classes

### KnowledgeDocument

Represents internal knowledge:

- Id: Unique identifier
- Title: Short description
- Body: Full content for semantic indexing

### OllamaEmbeddingGenerator

Generates embeddings via Ollama:

- Converts text into float[] embeddings
- Implements IDisposable for proper cleanup
- Returns embeddings ready for cosine similarity calculations

### SemanticSearchEngine

- Builds a semantic index from documents
- Computes similarity between query and document embeddings
- Returns the top-K relevant documents with scores

## Example Documents

| ID      | Title                              | Summary |
|---------|------------------------------------|---------|
| INC-101 | Redis Outage – Cache Saturation    | Redis cluster unavailable due to memory exhaustion; LRU eviction enabled to resolve |
| RUN-201 | Database Connection Pool Runbook   | Check connection pool saturation; increase pool size or fix leaks |
| INC-305 | High CPU Usage on API Nodes        | High CPU caused by inefficient JSON serialization; optimized serialization to fix |
| RUN-404 | Kubernetes Pod Restart Troubleshooting | Pod restarts caused by failing health checks or memory limits; adjust resources |

## Notes

- Local-first: no cloud services required.
- Perfect for engineering documentation search, incident response, and runbook retrieval.
- Similarity scores indicate relevance (higher is better).
- Can be extended to:
  - Larger datasets
  - Database or vector store integration
  - Streaming embedding computation

## Dependencies

- Microsoft.Extensions.AI 10.2.0
  – AI abstractions

- System.Numerics.Tensors 10.0.2
  – vector operations

## License

See LICENSE for details.

## Contributing

Contributions are welcome. Open an issue or submit a Pull Request to:

- Add new runbooks or incident documents
- Improve embedding handling
- Extend search features
- Integrate with database or UI
