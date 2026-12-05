using AgriConnect.Web.Authorization;
using AgriConnect.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using System.Security.Claims;

namespace AgriConnect.Web.Controllers
{
    [Authorize(Roles = AppRoles.Supplier)]
    public class SupplierController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly ILogger<SupplierController> _logger;
        private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

        public SupplierController(IHttpClientFactory clientFactory, ILogger<SupplierController> logger)
        {
            _clientFactory = clientFactory;
            _logger = logger;
        }

        // GET: /Supplier/Index
        public async Task<IActionResult> Index()
        {
            try
            {
                var client = _clientFactory.CreateClient("AgriConnectApi");
                var response = await client.GetAsync("api/supplyrequests/approved");
                if (!response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Could not load approved supply requests. API returned {StatusCode}: {ResponseBody}", response.StatusCode, responseBody);
                    ViewData["ErrorMessage"] = $"Could not load approved requests. API returned {(int)response.StatusCode} ({response.StatusCode}).";
                    return View(new List<SupplyRequestViewModel>());
                }

                var json = await response.Content.ReadAsStringAsync();
                var requests = JsonSerializer.Deserialize<List<SupplyRequestViewModel>>(json, JsonOptions)
                    ?? throw new JsonException("The approved requests response was empty.");
                return View(requests);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Could not reach the API while loading approved supply requests");
                ViewData["ErrorMessage"] = "Could not reach the supply request service. Check that the API is running, then try again.";
                return View(new List<SupplyRequestViewModel>());
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "The API returned invalid JSON for approved supply requests");
                ViewData["ErrorMessage"] = "The supply request service returned an invalid response. Please try again later.";
                return View(new List<SupplyRequestViewModel>());
            }
        }

        // GET: /Supplier/Quote/5
        [HttpGet]
        public async Task<IActionResult> Quote(int id)
        {
            try
            {
                var client = _clientFactory.CreateClient("AgriConnectApi");
                var response = await client.GetAsync($"api/supplyrequests/approved/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning("Could not load approved supply request {RequestId}. API returned {StatusCode}: {ResponseBody}", id, response.StatusCode, responseBody);
                    TempData["ErrorMessage"] = response.StatusCode == System.Net.HttpStatusCode.NotFound
                        ? $"Approved supply request #{id} was not found. It may no longer be available for quotation."
                        : $"Could not load supply request #{id}. API returned {(int)response.StatusCode} ({response.StatusCode}).";
                    return RedirectToAction(nameof(Index));
                }

                var json = await response.Content.ReadAsStringAsync();
                var request = JsonSerializer.Deserialize<SupplyRequestViewModel>(json, JsonOptions)
                    ?? throw new JsonException("The approved supply request response was empty.");

                return View(new SupplyQuotationViewModel
                {
                    SupplyRequestId = request.Id,
                    SupplierId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty,
                    FarmerId = request.FarmerId,
                    ItemName = request.ItemName,
                    Quantity = request.Quantity,
                    DeliveryLocation = request.DeliveryLocation,
                    PreferredDate = request.PreferredDate
                });
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Could not reach the API while loading approved supply request {RequestId}", id);
                TempData["ErrorMessage"] = "Could not reach the supply request service. Check that the API is running, then try again.";
                return RedirectToAction(nameof(Index));
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "The API returned invalid JSON for approved supply request {RequestId}", id);
                TempData["ErrorMessage"] = "The supply request service returned an invalid response. Please try again later.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /Supplier/Quote
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Quote(SupplyQuotationViewModel model)
        {
            var supplierId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(supplierId))
            {
                return Unauthorized();
            }

            ModelState.Remove(nameof(model.SupplierId));
            model.SupplierId = supplierId;
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var payload = new
            {
                model.SupplyRequestId,
                model.SupplierId,
                model.QuotedPrice,
                model.AvailableStock,
                model.DeliveryEstimation
            };

            try
            {
                var client = _clientFactory.CreateClient("AgriConnectApi");
                var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
                var response = await client.PostAsync("api/supplierquotations", content);
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = $"Your quotation for supply request #{model.SupplyRequestId} was submitted successfully.";
                    return RedirectToAction(nameof(Index));
                }

                var responseBody = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("Could not submit quotation for supply request {RequestId}. API returned {StatusCode}: {ResponseBody}", model.SupplyRequestId, response.StatusCode, responseBody);
                ModelState.AddModelError(string.Empty,
                    $"Could not submit the quotation. API returned {(int)response.StatusCode} ({response.StatusCode}). {responseBody}");
                return View(model);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Could not reach the API while submitting a quotation for supply request {RequestId}", model.SupplyRequestId);
                ModelState.AddModelError(string.Empty,
                    "Could not reach the quotation service. Check that the API is running, then try again.");
                return View(model);
            }
        }
    }
}
