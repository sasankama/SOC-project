using AgriConnect.Web.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text;
using System.Security.Claims;
using AgriConnect.Web.Models;

namespace AgriConnect.Web.Controllers
{
    [Authorize(Roles = AppRoles.Farmer)]
    public class FarmerController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly ILogger<FarmerController> _logger;

        public FarmerController(IHttpClientFactory clientFactory, ILogger<FarmerController> logger)
        {
            _clientFactory = clientFactory;
            _logger = logger;
        }

        // GET: /Farmer/Index
        public async Task<IActionResult> Index()
        {
            var client = _clientFactory.CreateClient("AgriConnectApi");
            var response = await client.GetAsync("api/supplyrequests");

            List<SupplyRequestViewModel> requests = new();
            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                requests = JsonSerializer.Deserialize<List<SupplyRequestViewModel>>(
                    jsonData,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                ) ?? new();
            }

            return View(requests);
        }

        // GET: /Farmer/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new SupplyRequestViewModel
            {
                FarmerId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty
            });
        }

        // POST: /Farmer/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SupplyRequestViewModel model)
        {
            var farmerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(farmerId))
            {
                return Unauthorized();
            }

            ModelState.Remove(nameof(model.FarmerId));
            model.FarmerId = farmerId;
            if (!ModelState.IsValid) return View(model);

            var client = _clientFactory.CreateClient("AgriConnectApi");
            var jsonPayload = JsonSerializer.Serialize(model);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            HttpResponseMessage response;
            try
            {
                response = await client.PostAsync("api/supplyrequests", content);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Could not reach the API while submitting a supply request for farmer {FarmerId}", model.FarmerId);
                ModelState.AddModelError(string.Empty,
                    "Could not reach the supply request service. Check that the API is running, then try again.");
                return View(model);
            }

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Supply request submitted successfully!";
                return RedirectToAction(nameof(Index));
            }

            var responseBody = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError(string.Empty,
                $"Could not save the supply request. API returned {(int)response.StatusCode} ({response.StatusCode}). {responseBody}");
            return View(model);
        }
    }
}