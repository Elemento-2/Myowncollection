using System.ComponentModel.DataAnnotations;
namespace MusicApi.Models
{
    public class Createmusicentrydto
    {
        [Required]
        public string Title { get; set; }
        [Required]
        public string Artist { get; set; }
        [Required]
        public string Album { get; set; } = null;
        [Required]
        public int Rating { get; set; }
        public string? Comment { get; set; }
    }
}
