using System.Text.Json.Serialization;

namespace SportZone_Blazor.Models;

public sealed class DiscountModel
{
    [JsonPropertyName("discountId")]
    public int DiscountId { get; set; }

    [JsonPropertyName("facId")]
    public int FacId { get; set; }

    [JsonPropertyName("code")]
    public string? Code { get; set; }

    [JsonPropertyName("discountPercentage")]
    public decimal? DiscountPercentage { get; set; }

    [JsonPropertyName("startDate")]
    public DateOnly? StartDate { get; set; }

    [JsonPropertyName("endDate")]
    public DateOnly? EndDate { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("isActive")]
    public bool? IsActive { get; set; }

    [JsonPropertyName("quantity")]
    public int? Quantity { get; set; }
}
