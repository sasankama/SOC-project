using AgriConnect.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgriConnect.Data;
using AgriConnect.Models;

namespace AgriConnect.Controllers
{
    [Route("api/officer/verifications")]
    [ApiController]
    [Authorize(Roles = AppRoles.Officer + "," + AppRoles.Administrator)]
    public class OfficerVerificationsController : ControllerBase
    {
        private readonly AgriConnectDbContext _context;

        public OfficerVerificationsController(AgriConnectDbContext context)
        {
            _context = context;
        }

        // GET: api/officer/verifications/pending
        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingVerifications()
        {
            // Fetch supply requests that are currently pending review
            var pendingRequests = await _context.SupplyRequests
                .Where(r => r.Status.ToLower() == "pending" &&   
                            r.FarmerId != "" &&
                            r.ItemName != "" &&
                            r.Quantity > 0)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return Ok(pendingRequests);
        }

        // PUT: api/officer/verifications/{id}/approve
        [HttpPut("{id}/approve")]
        public async Task<IActionResult> ApproveRequest(int id)
        {
            var request = await _context.SupplyRequests.FindAsync(id);
            if (request == null)
            {
                return NotFound(new { message = "Supply request not found." });
            }

            request.Status = "Approved";
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // PUT: api/officer/verifications/{id}/reject
        [HttpPut("{id}/reject")]
        public async Task<IActionResult> RejectRequest(int id)
        {
            var request = await _context.SupplyRequests.FindAsync(id);
            if (request == null)
            {
                return NotFound(new { message = "Supply request not found." });
            }

            request.Status = "Rejected";
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}