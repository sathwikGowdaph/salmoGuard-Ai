using System.ComponentModel.DataAnnotations;

namespace SalmoGuard.Api.Models
{
    public class Image
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string ImageUrl { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}
