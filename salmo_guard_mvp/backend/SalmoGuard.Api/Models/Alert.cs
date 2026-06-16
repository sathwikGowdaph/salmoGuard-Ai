using System.ComponentModel.DataAnnotations;

namespace SalmoGuard.Api.Models
{
    public class Alert
    {
        public int Id { get; set; }
        public int PredictionId { get; set; }
        public string AlertType { get; set; }
        public string Status { get; set; } = "New";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
