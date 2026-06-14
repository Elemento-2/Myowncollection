using MusicApi.Services;
using System.Text.Json;

public class LastFmService : ILastFmService
{
    private readonly HttpClient _http;
    private readonly IConfiguration _config;

    public LastFmService(HttpClient http, IConfiguration config)
    {
        _http = http;
        _config = config;
    }

    public async Task<string?> GetAlbumImage(string artist, string album)
    {
        var key = _config["LastFm:ApiKey"];

        var url =
            $"http://ws.audioscrobbler.com/2.0/?method=album.getinfo" +
            $"&api_key={key}" +
            $"&artist={Uri.EscapeDataString(artist)}" +
            $"&album={Uri.EscapeDataString(album)}" +
            $"&format=json";

        var res = await _http.GetAsync(url);

        if (!res.IsSuccessStatusCode)
            return null;

        var json = await res.Content.ReadAsStringAsync();

        using var doc = JsonDocument.Parse(json);

        if (!doc.RootElement.TryGetProperty("album", out var albumNode))
            return null;

        var images = albumNode.GetProperty("image");

        // Last.fm returns multiple sizes — take the largest
        var last = images[images.GetArrayLength() - 1];

        return last.GetProperty("#text").GetString();
    }
}
