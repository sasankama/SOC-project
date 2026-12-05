using AgriConnect.Web.Authorization;
using AgriConnect.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace AgriConnect.Web.Controllers
{
    [Authorize(Roles = AppRoles.Officer)]
    public class OfficerController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;

        public OfficerController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        // GET: /Officer/Verifications
        public async Task<IActionResult> Verifications()
        {
            var client = _clientFactory.CreateClient("AgriConnectApi");
            var response = await client.GetAsync("api/officer/verifications/pending");

            List<SupplyRequestViewModel> requests = new();
            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                requests = JsonSerializer.Deserialize<List<SupplyRequestViewModel>>(
                    jsonString,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                ) ?? new();
            }

            return View(requests);
        }

        // POST: /Officer/Approve/5
        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            var client = _clientFactory.CreateClient("AgriConnectApi");
            var response = await client.PutAsync($"api/officer/verifications/{id}/approve", null);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = $"Supply request #{id} has been successfully approved.";
            }
            else
            {
                TempData["ErrorMessage"] = $"Failed to approve supply request #{id}. Status: {response.StatusCode}";
            }

            return RedirectToAction(nameof(Verifications));
        }

        // POST: /Officer/Reject/5
        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            var client = _clientFactory.CreateClient("AgriConnectApi");
            var response = await client.PutAsync($"api/officer/verifications/{id}/reject", null);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = $"Supply request #{id} has been rejected.";
            }
            else
            {
                TempData["ErrorMessage"] = $"Failed to reject supply request #{id}. Status: {response.StatusCode}";
            }

            return RedirectToAction(nameof(Verifications));
        }
    }
}