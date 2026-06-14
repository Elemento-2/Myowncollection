namespace MusicApi.Services;

    public interface ILastFmService
    {
        Task<string?> GetAlbumImage(string artist, string album);
    }


