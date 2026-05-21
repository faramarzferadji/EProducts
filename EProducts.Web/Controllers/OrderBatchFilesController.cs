using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
//using Order.Api.Models.Dto;

namespace EProducts.Web.Controllers
{
    public class OrderBatchFilesController : Controller
    {
        private readonly HttpClient _httpClient;
        public OrderBatchFilesController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("OrderApi");
        }

        // GET: /OrderBatchFiles
        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("/api/OrderBatchFiles");
            var json = await response.Content.ReadAsStringAsync();
            var batches = JsonSerializer.Deserialize<List<EProducts.Web.Models.OrderBatchFileDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return View(batches);
        }

        // GET: /OrderBatchFiles/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var response = await _httpClient.GetAsync($"/api/OrderBatchFiles/{id}/orders");
            var json = await response.Content.ReadAsStringAsync();
            var orders = JsonSerializer.Deserialize<List<EProducts.Web.Models.OrderHeaderDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            ViewBag.BatchFileId = id;
            return View(orders);
        }

        // POST: /OrderBatchFiles/Create
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] List<int> orderHeaderIds)
        {
            var content = new StringContent(JsonSerializer.Serialize(orderHeaderIds), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("/api/OrderBatchFiles", content);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");
            TempData["Error"] = "Failed to create batch.";
            return RedirectToAction("Index");
        }
    
        public string UserEmail { get; set; }
        public string OrderStatus { get; set; }
        public string PaymentStatus { get; set; }
        public double OrderTotal { get; set; }
        public string OrderDate { get; set; }
    }
}
