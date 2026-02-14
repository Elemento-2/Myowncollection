namespace MusicApi.Services;

public interface IAiReviewService    {
    Task<string> GenerateReviewAsync(

        string title,
        string artist,
        string album,
        int rating,
        string? comment
    );
      
}

