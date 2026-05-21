using Microsoft.AspNetCore.Mvc;

namespace EProducts.Web.Controllers
{
    public class DiagnosticsController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<DiagnosticsController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public DiagnosticsController(
            IConfiguration configuration, 
            ILogger<DiagnosticsController> logger,
            IHttpClientFactory httpClientFactory)
        {
            _configuration = configuration;
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var diagnostics = new DiagnosticsViewModel
            {
                AuthApiUrl = _configuration["ServiceUrls:AuthAPI"] ?? "Not configured",
                ProductApiUrl = _configuration["ServiceUrls:ProductAPI"] ?? "Not configured",
                AuthApiStatus = await CheckApiHealthAsync(_configuration["ServiceUrls:AuthAPI"]),
                ProductApiStatus = await CheckApiHealthAsync(_configuration["ServiceUrls:ProductAPI"])
            };

            return View(diagnostics);
        }

        private async Task<ApiHealthStatus> CheckApiHealthAsync(string? apiUrl)
        {
            if (string.IsNullOrEmpty(apiUrl))
            {
                return new ApiHealthStatus
                {
                    IsHealthy = false,
                    Message = "API URL not configured",
                    StatusCode = 0
                };
            }

            try
            {
                var client = _httpClientFactory.CreateClient();
                client.Timeout = TimeSpan.FromSeconds(5);

                var response = await client.GetAsync(apiUrl);

                return new ApiHealthStatus
                {
                    IsHealthy = response.IsSuccessStatusCode,
                    Message = response.IsSuccessStatusCode ? "API is running" : $"API returned {response.StatusCode}",
                    StatusCode = (int)response.StatusCode
                };
            }
            catch (HttpRequestException ex)
            {
                return new ApiHealthStatus
                {
                    IsHealthy = false,
                    Message = $"Cannot connect: {ex.Message}",
                    StatusCode = 0
                };
            }
            catch (TaskCanceledException)
            {
                return new ApiHealthStatus
                {
                    IsHealthy = false,
                    Message = "Connection timeout - API may not be running",
                    StatusCode = 0
                };
            }
            catch (Exception ex)
            {
                return new ApiHealthStatus
                {
                    IsHealthy = false,
                    Message = $"Error: {ex.Message}",
                    StatusCode = 0
                };
            }
        }
    }

    public class DiagnosticsViewModel
    {
        public string AuthApiUrl { get; set; } = string.Empty;
        public string ProductApiUrl { get; set; } = string.Empty;
        public ApiHealthStatus AuthApiStatus { get; set; } = new();
        public ApiHealthStatus ProductApiStatus { get; set; } = new();
    }

    public class ApiHealthStatus
    {
        public bool IsHealthy { get; set; }
        public string Message { get; set; } = string.Empty;
        public int StatusCode { get; set; }
    }
}
