using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalmoGuard.Api.Data;

namespace SalmoGuard.Api.Controllers
{
    [ApiController]
    [Route("api/predictions")]
    public class PredictionsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public PredictionsController(AppDbContext db) { _db = db; }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int page = 1, int pageSize = 25)
        {
            var q = _db.Predictions.OrderByDescending(p => p.CreatedAt).Include(p => p.ImageId).AsQueryable();
            var list = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return Ok(list);
        }
    }
}
