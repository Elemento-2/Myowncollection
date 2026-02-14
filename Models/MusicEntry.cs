using System.ComponentModel.DataAnnotations;
namespace MusicApi.Models
{
    public class MusicEntry
    {
        [Required]
        public int id { get; set; }
        [Required]
        public int UserId { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        
        public string Artist { get; set; }

        [Required]
        public string Album { get; set; }
        [Required]
        public int Rating { get; set; }
        
        public string? Comment { get; set; }
        public string? AiReview { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
