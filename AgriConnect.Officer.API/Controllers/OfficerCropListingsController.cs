using AgriConnect.Officer.API.Authorization;
using AgriConnect.Officer.API.Data;
using AgriConnect.Officer.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.Officer.API.Controllers
{
    [Route("api/officer/croplistings")]
    [ApiController]
    [Authorize(Roles = AppRoles.Officer + "," + AppRoles.Administrator)]
    public class OfficerCropListingsController : ControllerBase
    {
        private readonly OfficerDbContext _context;

                public OfficerCropListingsController(OfficerDbContext context)
        {
            _context = context;
        }

        [HttpGet("pending")]
        [ProducesResponseType(typeof(IEnumerable<CropListing>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CropListing>>> GetPendingCropListings()
        {
            return await _context.CropListings
                .Where(listing => listing.Status.ToUpper() == "PENDING")
                .OrderByDescending(listing => listing.PostedDate)
                .ToListAsync();
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(CropListing), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CropListing>> GetCropListing(int id)
        {
            var listing = await _context.CropListings.FindAsync(id);
            return listing == null ? NotFound() : Ok(listing);
        }

        [HttpPut("{id:int}/approve")]
        [ProducesResponseType(typeof(CropListing), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public Task<ActionResult<CropListing>> ApproveCropListing(int id)
        {
            return ReviewCropListing(id, "Approved");
        }

        [HttpPut("{id:int}/reject")]
        [ProducesResponseType(typeof(CropListing), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public Task<ActionResult<CropListing>> RejectCropListing(int id)
        {
            return ReviewCropListing(id, "Rejected");
        }

        private async Task<ActionResult<CropListing>> ReviewCropListing(int id, string status)
        {
            var listing = await _context.CropListings.FindAsync(id);
            if (listing == null)
            {
                return NotFound(new { message = "Crop listing not found." });
            }

            if (!string.Equals(listing.Status, "Pending", StringComparison.OrdinalIgnoreCase))
            {
                return Conflict(new { message = $"Crop listing is already {listing.Status}. Only pending listings can be reviewed." });
            }

            listing.Status = status;
            await _context.SaveChangesAsync();

            return Ok(listing);
        }
    }
}
