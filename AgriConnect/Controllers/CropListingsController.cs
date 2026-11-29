using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgriConnect.Data;
using AgriConnect.Models;

namespace AgriConnect.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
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
        public async Task<ActionResult<CropListing>> PostCropListing(CropListing cropListing)
        {
            _context.CropListings.Add(cropListing);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCropListing), new { id = cropListing.Id }, cropListing);
        }

        // DELETE: api/croplistings/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCropListing(int id)
        {
            var cropListing = await _context.CropListings.FindAsync(id);
            if (cropListing == null)
            {
                return NotFound();
            }

            _context.CropListings.Remove(cropListing);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}