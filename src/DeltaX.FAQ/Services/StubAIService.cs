using System.Text;
using System.Text.Json;

namespace DeltaX.FAQ.Services;
public class StubAIService : IAIService
{
    private readonly IConfiguration _config;
    private readonly ILogger<StubAIService> _logger;
    private readonly HttpClient _httpClient;

    public StubAIService(IConfiguration config, ILogger<StubAIService> logger, HttpClient httpClient)
    {
        _config = config;
        _logger = logger;
        _httpClient = httpClient;
    }

    public async Task<AIResponse> GenerateDraftAsync(string question, CancellationToken ct = default)
    {
        try
        {
            var apiKey = _config["GEMINI_API_KEY"] ?? Environment.GetEnvironmentVariable("GEMINI_API_KEY");

            if (string.IsNullOrEmpty(apiKey))
            {
                _logger.LogWarning("Gemini API key not configured, returning default response");
                return new AIResponse("Please configure GEMINI_API_KEY environment variable to enable AI-powered draft answers.");
            }

            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}";

            var prompt = $"""
                Generate a concise and helpful FAQ answer for the following question:

                Question: {question}

                Requirements:
                - Keep the answer clear and professional
                - Make it suitable for an FAQ section
                - Keep it under 200 words
                - Be direct and informative
                """;

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[] { new { text = prompt } }
                    }
                }
            };

            var jsonContent = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json"
            );
            

            var response = await _httpClient.PostAsync(url, jsonContent, ct);
            response.EnsureSuccessStatusCode();

            var responseBody = await response.Content.ReadAsStringAsync(ct);
            var jsonDoc = JsonDocument.Parse(responseBody);
            var draftAnswer = jsonDoc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return new AIResponse(draftAnswer ?? "Unable to generate a response. Please try again.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating draft from Gemini API");
            return new AIResponse($"Error generating draft: {ex.Message}. Please try again or enter the answer manually.");
        }
    }
}