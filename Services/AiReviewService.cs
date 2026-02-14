/*using System.Text;
using System.Net.Http.Headers;
using System.Text.Json;


namespace MusicApi.Services;


public class AiReviewService : IAiReviewService
{
    private readonly IConfiguration _config;
    private readonly HttpClient _httpClient;
    public AiReviewService(IConfiguration config, HttpClient httpClient)
    {
        _config = config;
        _httpClient = httpClient;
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
        Roast the review and rating given to song, go full ragebait.
        Song: {title}
        Artist: {artist}
        Album: {album}
        Rating: {rating}
        Comment: {comment ?? "None"}
        Tone: Rude, modern slang.
        """;

        var body = new
        {
            model = _config["OpenAI:Model"],
            messages = new[]
            {
            new { role = "user", content = prompt }
            }
        };
        var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _config["OpenAI:ApiKey"]);
        request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? "No review generated.";

    }
    
}*/

