using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using SportZone_Blazor.Models;

namespace SportZone_Blazor.Services;

public sealed class DiscountService : IDiscountService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<DiscountService> _logger;

    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    public DiscountService(HttpClient httpClient, ILogger<DiscountService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<DiscountModel?> ValidateCodeAsync(int facilityId, string code, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync(
                $"api/Discount/validate?facId={facilityId}&code={Uri.EscapeDataString(code)}",
                cancellationToken);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound ||
                response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<DiscountModel>(SerializerOptions, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to validate discount code {Code} for facility {FacilityId}", code, facilityId);
            return null;
        }
    }
}
