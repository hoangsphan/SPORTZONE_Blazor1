using SportZone_Blazor.Models;

namespace SportZone_Blazor.Services;

public interface IDiscountService
{
    Task<DiscountModel?> ValidateCodeAsync(int facilityId, string code, CancellationToken cancellationToken = default);
}
