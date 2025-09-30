using BulletinBoardApi.Models;
using BulletinBoardApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BulletinBoardApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdsController : ControllerBase
    {
        private readonly IAdRepository _repo;
        public AdsController(IAdRepository repo) => _repo = repo;

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? q, [FromQuery] string? category, [FromQuery] double? lat, [FromQuery] double? lng, [FromQuery] double? maxKm)
        {
            var ads = (await _repo.GetAllAsync()).AsQueryable();
            if (!string.IsNullOrWhiteSpace(q)) ads = ads.Where(a => a.Title.Contains(q, StringComparison.OrdinalIgnoreCase) || a.Description.Contains(q, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(category)) ads = ads.Where(a => a.Category == category);
            if (lat.HasValue && lng.HasValue && maxKm.HasValue)
            {
                ads = ads.Where(a => a.Latitude.HasValue && a.Longitude.HasValue && DistanceKm(lat.Value, lng.Value, a.Latitude.Value, a.Longitude.Value) <= maxKm.Value);
            }
            return Ok(ads);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id) => (await _repo.GetByIdAsync(id)) is Ad ad ? Ok(ad) : NotFound();

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Ad ad) 
        { 
            await _repo.AddAsync(ad); return CreatedAtAction(nameof(Get), new { id = ad.Id }, ad); 
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] Ad updated) 
        { 
            if (id != updated.Id) 
                return BadRequest(); 
            await _repo.UpdateAsync(updated); 
            return NoContent(); 
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id) 
        { 
            await _repo.DeleteAsync(id); return NoContent(); 
        }

        private static double DistanceKm(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371;
            double dLat = ToRad(lat2 - lat1), dLon = ToRad(lon2 - lon1);
            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) + Math.Cos(ToRad(lat1)) * Math.Cos(ToRad(lat2)) * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }
        private static double ToRad(double deg) => deg * (Math.PI / 180);
    }

}
