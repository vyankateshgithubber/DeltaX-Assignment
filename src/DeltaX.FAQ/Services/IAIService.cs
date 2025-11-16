namespace DeltaX.FAQ.Services;

public record AIResponse(string DraftAnswer);

public interface IAIService
{
    Task<AIResponse> GenerateDraftAsync(string question, CancellationToken ct = default);
}