using MusicApi.Models;

namespace MusicApi.Services;

public interface IMusicService
    {
    Task<List<MusicEntry>> GetAllAsync(int UserId);
    Task<MusicEntry?> GetByIdAsync(int id, int UserId);
    Task<MusicEntry> CreateAsync(Createmusicentrydto dto, int UserId);
    Task<bool> UpdateAsync(int id, UpdateMusicEntrydto dto, int UserId);
    Task<bool> DeleteAsync(int id,int UserId);
    Task<string?> GetOrCreateAiReviewAsync(int entryId, int UserId, IAiReviewService aiService);

}

