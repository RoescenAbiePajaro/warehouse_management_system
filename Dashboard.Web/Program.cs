using Dashboard.Web.Components;
using Dashboard.Web.Services;
using Microsoft.Extensions.Configuration;
using Syncfusion.Blazor;
using System.Buffers.Text;

var builder = WebApplication.CreateBuilder(args);

ConfigurationManager Configuration = builder.Configuration;

string baseUrl = Configuration.GetSection("ApiBaseUrl").Value.ToString();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSyncfusionBlazor();

builder.Services.AddHttpClient<ICooperative, SCooperative>(client =>
{
    client.BaseAddress = new Uri(baseUrl);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MzgyOTg0MkAzMjM5MmUzMDJlMzAzYjMyMzkzYmdtVGN2YjUvNFFIUUZ3alVlcEdYMGEvUGZQcVZVZE9BeDdrMkdiZ3dxTEU9");

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
