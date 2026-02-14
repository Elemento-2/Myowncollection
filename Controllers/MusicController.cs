using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicApi.Models;
using MusicApi.Data;
using MusicApi.Services;
using System.Security.Claims;
namespace MusicApi.Controllers;

[Authorize]
[ApiController]
[Route("api/music")]

public class MusicController : ControllerBase
{
    public readonly IMusicService _service;
    public MusicController(IMusicService service)
    {
        _service = service;
    }
    private int GetUserId() =>
    int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _service.GetAllAsync(GetUserId()));
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var entry = await _service.GetByIdAsync(id, GetUserId());
        return entry == null? NotFound() : Ok(entry);
    }
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Createmusicentrydto dto) {
        {
            Console.WriteLine(User.Identity?.IsAuthenticated);
            var entry = await _service.CreateAsync(dto, GetUserId());
            return CreatedAtAction(nameof(GetById), new { id = entry.id }, entry);
        } }
    [HttpPost("{id:int}/ai-review")]
    public async Task<IActionResult> GenerateAiReview(
    int id,
    [FromServices] IAiReviewService aiService)
    {
        var review = await _service.GetOrCreateAiReviewAsync(
            id,
            GetUserId(),
            aiService
            );
        return review == null ? NotFound() : Ok(new { review });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id,[FromBody] UpdateMusicEntrydto dto)
    {
        var updated = await _service.UpdateAsync(id, dto, GetUserId());
        return updated ? NoContent() : NotFound();
    }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id, GetUserId());
        return deleted ? NoContent() : NotFound();
    }
}
