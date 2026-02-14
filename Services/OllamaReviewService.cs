using System.Text;
using System.Text.Json;

namespace MusicApi.Services;

public class OllamaReviewService : IAiReviewService
{
    private readonly HttpClient _http;
    public OllamaReviewService(HttpClient http)
    {
        _http = http;
    }
    public async Task<string> GenerateReviewAsync(
        string title,
        string artist,
        string album,
        int rating,
        string? comment
        )
    {
        var prompt = $"""
        Roast the rating given to the track
        song: {title}
        artist: {artist}
        album: {album}
        rating: {rating}/10
        comment: {comment ?? "No comment provided"}
        tone: max ragebait
        dont mention tone in the response
        """;
        var body = new
        {
            model = "llama3:8b",
            prompt = prompt,
            stream = false
        };
        var response = await _http.PostAsync(
             "http://localhost:11434/api/generate",
             new StringContent(
                 JsonSerializer.Serialize(body),
                 Encoding.UTF8,
                 "application/json"
                 ));
        if(!response.IsSuccessStatusCode)
        {
            return "Local llama dead";
        }
        using var doc = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync()
            );
        return doc.RootElement.GetProperty("response").GetString()!;
    }
}

