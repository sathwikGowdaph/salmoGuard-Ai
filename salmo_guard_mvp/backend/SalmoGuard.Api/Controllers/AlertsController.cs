using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalmoGuard.Api.Data;

namespace SalmoGuard.Api.Controllers
{
    [ApiController]
    [Route("api/alerts")]
    public class AlertsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AlertsController(AppDbContext db) { _db = db; }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _db.Alerts.OrderByDescending(a => a.CreatedAt).ToListAsync());
    }
}
