using AgriConnect.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgriConnect.Data;
using AgriConnect.Models;
using System.Security.Claims;

namespace AgriConnect.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = AppRoles.Farmer + "," + AppRoles.Officer + "," + AppRoles.Administrator)]
    public class CropListingsController : ControllerBase
    {
        private readonly AgriConnectDbContext _context;

        public CropListingsController(AgriConnectDbContext context)
        {
            _context = context;
        }

        // GET: api/croplistings
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CropListing>>> GetCropListings()
        {
            return await _context.CropListings.ToListAsync();
        }

        // GET: api/croplistings/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CropListing>> GetCropListing(int id)
        {
            var cropListing = await _context.CropListings.FindAsync(id);

            if (cropListing == null)
            {
                return NotFound();
            }

            return cropListing;
        }

        // POST: api/croplistings
        [HttpPost]
        [Authorize(Roles = AppRoles.Farmer)]
        public async Task<ActionResult<CropListing>> PostCropListing(CropListing cropListing)
        {
            cropListing.FarmerId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            _context.CropListings.Add(cropListing);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCropListing), new { id = cropListing.Id }, cropListing);
        }

        // DELETE: api/croplistings/5
        [HttpDelete("{id}")]
        [Authorize(Roles = AppRoles.Farmer + "," + AppRoles.Administrator)]
        public async Task<IActionResult> DeleteCropListing(int id)
        {
            var cropListing = await _context.CropListings.FindAsync(id);
            if (cropListing == null)
            {
                return NotFound();
            }

            if (User.IsInRole(AppRoles.Farmer) &&
                cropListing.FarmerId != User.FindFirstValue(ClaimTypes.NameIdentifier))
            {
                return NotFound();
            }

            _context.CropListings.Remove(cropListing);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}