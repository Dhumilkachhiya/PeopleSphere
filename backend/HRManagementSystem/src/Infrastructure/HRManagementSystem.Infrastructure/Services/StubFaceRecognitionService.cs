using HRManagementSystem.Application.Interfaces;

namespace HRManagementSystem.Infrastructure.Services;

/// <summary>
/// Stub implementation of IFaceRecognitionService for local environments without native Dlib libraries/models.
/// </summary>
public class StubFaceRecognitionService : IFaceRecognitionService
{
    public double[] ExtractEmbedding(byte[] imageBytes)
    {
        throw new NotSupportedException(
            "Face recognition is disabled in local stub mode. Native Dlib libraries and face models are required.");
    }

    public bool CompareEmbeddings(double[] registeredEmbedding, double[] newEmbedding, double tolerance = 0.6)
    {
        throw new NotSupportedException(
            "Face recognition is disabled in local stub mode. Native Dlib libraries and face models are required.");
    }
}
