using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalmoGuard.Api.Data;
using SalmoGuard.Api.Models;

namespace SalmoGuard.Api.Controllers
{
    [ApiController]
    [Route("api/images")]
    public class ImagesController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;
        private readonly IHttpClientFactory _httpFactory;
        private readonly IWebHostEnvironment _env;
        public ImagesController(AppDbContext db, IConfiguration config, IHttpClientFactory httpFactory, IWebHostEnvironment env)
        {
            _db = db; _config = config; _httpFactory = httpFactory; _env = env;
        }

        [Authorize]
        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] IFormFile file)
        {
            if (file == null) return BadRequest("No file");
            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var ext = Path.GetExtension(file.FileName).ToLower();
            if (!allowed.Contains(ext)) return BadRequest("Invalid format");

            var imagesPath = Path.Combine(_env.ContentRootPath, "wwwroot", "images");
            Directory.CreateDirectory(imagesPath);
            var fileName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(imagesPath, fileName);
            await using (var stream = System.IO.File.Create(filePath)) { await file.CopyToAsync(stream); }

            var image = new Image { UserId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value), ImageUrl = $"/images/{fileName}" };
            _db.Images.Add(image);
            await _db.SaveChangesAsync();

            // Call AI service
            var aiUrl = _config["AiService:Url"]?.TrimEnd('/') + "/predict";
            var client = _httpFactory.CreateClient();
            using var content = new MultipartFormDataContent();
            using var fs = System.IO.File.OpenRead(filePath);
            content.Add(new StreamContent(fs), "file", fileName);
            var resp = await client.PostAsync(aiUrl, content);
            if (!resp.IsSuccessStatusCode) return StatusCode(502, "AI service error");
            var json = await resp.Content.ReadFromJsonAsync<PredictionResult>();

            var pred = new Prediction { ImageId = image.Id, PredictionResult = json.prediction, Confidence = json.confidence, Recommendation = json.recommendation };
            _db.Predictions.Add(pred);
            await _db.SaveChangesAsync();

            if (json.prediction.Contains("Abnormal") && json.confidence > 80)
            {
                var alert = new Alert { PredictionId = pred.Id, AlertType = "AbnormalVent" };
                _db.Alerts.Add(alert);
                await _db.SaveChangesAsync();
            }

            return Ok(new { image.Id, image.ImageUrl, prediction = pred.PredictionResult, pred.Confidence, pred.Recommendation });
        }

        private class PredictionResult { public string prediction { get; set; } public double confidence { get; set; } public string recommendation { get; set; } }
    }
}
