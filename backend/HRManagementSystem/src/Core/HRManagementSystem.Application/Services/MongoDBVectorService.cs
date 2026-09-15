using System.Collections.Concurrent;
using HRManagementSystem.Application.Interfaces;

namespace HRManagementSystem.Application.Services;

/// <summary>
/// Thread-safe in-memory vector store used when MongoDB is not configured locally.
/// </summary>
public class MongoDBVectorService : IMongoDBVectorService
{
    private readonly ConcurrentBag<VectorDocument> _documents = [];

    public Task InsertDocumentAsync(VectorDocument document, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _documents.Add(document);
        return Task.CompletedTask;
    }

    public Task<List<VectorDocument>> GetAllDocumentsAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(_documents.ToList());
    }

    public Task DeleteAllDocumentsAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _documents.Clear();
        return Task.CompletedTask;
    }
}
