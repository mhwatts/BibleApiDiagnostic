using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

[ApiController]
[Route("api/[controller]")]
public class DiagnosticsController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<DiagnosticsController> _logger;

    public DiagnosticsController(IHttpClientFactory httpClientFactory, ILogger<DiagnosticsController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet("bible-api-test")]
    public async Task<IActionResult> TestBibleApiConnectivity()
    {
        var client = _httpClientFactory.CreateClient();
        try
        {
            var response = await client.GetAsync("https://bible-api.com/john%203:16");
            var content = await response.Content.ReadAsStringAsync();
            _logger.LogInformation("Bible API Test Response: {Content}", content);

            return Ok(new { success = true, statusCode = response.StatusCode, response = content });
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error reaching Bible API.");
            return StatusCode(500, new { success = false, message = ex.Message });
        }
    }
}