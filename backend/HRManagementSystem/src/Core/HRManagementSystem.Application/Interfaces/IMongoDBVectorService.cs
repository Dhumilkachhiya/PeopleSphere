namespace HRManagementSystem.Application.Interfaces;

public sealed class VectorDocument
{
    public string EntityType { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public List<float> Embedding { get; set; } = [];
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public interface IMongoDBVectorService
{
    Task InsertDocumentAsync(VectorDocument document, CancellationToken cancellationToken = default);
    Task<List<VectorDocument>> GetAllDocumentsAsync(CancellationToken cancellationToken = default);
    Task DeleteAllDocumentsAsync(CancellationToken cancellationToken = default);
}
