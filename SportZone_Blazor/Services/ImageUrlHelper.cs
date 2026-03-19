namespace SportZone_Blazor.Services;

public static class ImageUrlHelper
{
    private const string Placeholder = "https://placehold.co/600x400?text=SportZone";

    public static string Resolve(string? relativeUrl, string apiBaseUrl)
    {
        if (string.IsNullOrWhiteSpace(relativeUrl))
            return Placeholder;

        if (relativeUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            return relativeUrl;

        var baseUrl = apiBaseUrl.TrimEnd('/');
        var path = relativeUrl.TrimStart('/');
        return $"{baseUrl}/{path}";
    }
}
