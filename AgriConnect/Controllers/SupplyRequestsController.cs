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
    public class SupplyRequestsController : ControllerBase
    {
        private readonly AgriConnectDbContext _context;

        public SupplyRequestsController(AgriConnectDbContext context)
        {
            _context = context;
        }

        // GET: api/supplyrequests
        [HttpGet]
        [Authorize(Roles = AppRoles.Farmer + "," + AppRoles.Officer + "," + AppRoles.Administrator)]
        public async Task<ActionResult<IEnumerable<SupplyRequest>>> GetSupplyRequests()
        {
            var requests = _context.SupplyRequests
                .Where(r => r.FarmerId != "" && r.ItemName != "" && r.Quantity > 0);

            if (User.IsInRole(AppRoles.Farmer))
            {
                var farmerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                requests = requests.Where(r => r.FarmerId == farmerId);
            }

            return await requests
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        // GET: api/supplyrequests/approved
        [HttpGet("approved")]
        [Authorize(Roles = AppRoles.Supplier + "," + AppRoles.Administrator)]
        public async Task<ActionResult<IEnumerable<SupplyRequest>>> GetApprovedSupplyRequests()
        {
            return await _context.SupplyRequests
                .Where(r => r.Status == "Approved" && r.FarmerId != "" && r.ItemName != "" && r.Quantity > 0)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        // GET: api/supplyrequests/approved/5
        [HttpGet("approved/{id:int}")]
        [Authorize(Roles = AppRoles.Supplier + "," + AppRoles.Administrator)]
        public async Task<ActionResult<SupplyRequest>> GetApprovedSupplyRequest(int id)
        {
            var request = await _context.SupplyRequests
                .FirstOrDefaultAsync(r => r.Id == id && r.Status == "Approved");

            return request == null ? NotFound() : request;
        }

        // POST: api/supplyrequests
        [HttpPost]
        [Authorize(Roles = AppRoles.Farmer)]
        public async Task<ActionResult<SupplyRequest>> PostSupplyRequest(SupplyRequest supplyRequest)
        {
            supplyRequest.FarmerId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            supplyRequest.ItemName = supplyRequest.ItemName?.Trim() ?? string.Empty;
            supplyRequest.DeliveryLocation = supplyRequest.DeliveryLocation?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(supplyRequest.FarmerId) ||
                string.IsNullOrWhiteSpace(supplyRequest.ItemName) ||
                string.IsNullOrWhiteSpace(supplyRequest.DeliveryLocation) ||
                supplyRequest.Quantity <= 0)
            {
                return BadRequest(new { message = "Farmer ID, item name, quantity, and delivery location are required." });
            }

            if (supplyRequest.PreferredDate == default)
            {
                supplyRequest.PreferredDate = DateTime.UtcNow.Date.AddDays(7);
            }

            supplyRequest.Status = "Pending";
            supplyRequest.CreatedAt = DateTime.UtcNow;

            _context.SupplyRequests.Add(supplyRequest);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetSupplyRequests), new { id = supplyRequest.Id }, supplyRequest);
        }
    }
}