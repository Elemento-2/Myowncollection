using Microsoft.EntityFrameworkCore;
using MusicApi.Data;
using MusicApi.Models;


namespace MusicApi.Services;

public class MusicService : IMusicService
{
    private readonly AppDbContext _context;
    public MusicService(AppDbContext context)
    {
        _context = context;
    }    
    public async Task<List<MusicEntry>> GetAllAsync(int UserId)
    {
        return await _context.MusicEntries.Where(m=>m.UserId==UserId).ToListAsync();
    }
    public async Task<MusicEntry?> GetByIdAsync(int id,int UserId)
    {
        return await _context.MusicEntries.FindAsync(id);
    }

    public async Task<MusicEntry> CreateAsync(Createmusicentrydto dto,int UserId) {
        {
            var entry = new MusicEntry
            {
                Title = dto.Title,
                Artist = dto.Artist,
                Album = dto.Album,
                Rating = dto.Rating,
                Comment = dto.Comment,
                UserId = UserId

            };
            _context.MusicEntries.Add(entry);
            await _context.SaveChangesAsync();
            return entry;
        } }
    public async Task<bool> UpdateAsync(int UserId, UpdateMusicEntrydto dto,int id)
    {
        var entry = await _context.MusicEntries.FirstOrDefaultAsync(m=>m.id==id && m.UserId==UserId);
        if (entry == null)
            return false;
        entry.Title = dto.Title;
        entry.Artist = dto.Artist;
        entry.Album = dto.Album;
        entry.Rating = dto.Rating;
        entry.Comment = dto.Comment;
        await _context.SaveChangesAsync();
        Console.WriteLine($"UserId from token: {UserId}");
        Console.WriteLine($"Entry id: {id}");

        return true;
    }
    public async Task<bool> DeleteAsync(int id,int UserId)
    {
        var entry = await _context.MusicEntries.FirstOrDefaultAsync(m=>m.id==id && m.UserId==UserId);
        if (entry == null)
            return false;
        _context.MusicEntries.Remove(entry);
        await _context.SaveChangesAsync();
        return true;
    }
    public async Task<string?> GetOrCreateAiReviewAsync(
    int entryId,
    int userId,
    IAiReviewService aiService
)
    {
        var entry = await _context.MusicEntries
            .FirstOrDefaultAsync(e => e.id == entryId && e.UserId == userId);

        if (entry == null)
            return null;

        //  Cache hit
        if (!string.IsNullOrEmpty(entry.AiReview))
            return entry.AiReview;

        //  Cache miss → generate
        var aiText = await aiService.GenerateReviewAsync(
            entry.Title,
            entry.Artist,
            entry.Album,
            entry.Rating,
            entry.Comment
        );

        entry.AiReview = aiText;
        await _context.SaveChangesAsync();

        return aiText;
    }

}

