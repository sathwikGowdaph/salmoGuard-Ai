using System.ComponentModel.DataAnnotations;

namespace SalmoGuard.Api.Models
{
    public class Prediction
    {
        public int Id { get; set; }
        public int ImageId { get; set; }
        public string PredictionResult { get; set; }
        public double Confidence { get; set; }
        public string Recommendation { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
