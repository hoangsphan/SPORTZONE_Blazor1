using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using SportZone_Blazor;
using SportZone_Blazor.Models;
using SportZone_Blazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var apiBaseUrl = builder.Configuration["Api:BaseUrl"] ?? builder.HostEnvironment.BaseAddress;

if (string.IsNullOrWhiteSpace(apiBaseUrl))
{
    throw new InvalidOperationException("API base URL is not configured. Set Api:BaseUrl in wwwroot/appsettings.json.");
}

builder.Services.AddSingleton(new ApiSettings { BaseUrl = apiBaseUrl.TrimEnd('/') });

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(apiBaseUrl)
});

builder.Services.AddScoped<IFacilityService, FacilityService>();
builder.Services.AddScoped<IFieldService, FieldService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IDiscountService, DiscountService>();

await builder.Build().RunAsync();
