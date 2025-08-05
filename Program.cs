using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NetCoreAI.Project19_CreateStory.Models;
using NetCoreAI.Project19_CreateStory.Services;
using NetCoreAI.Project19_CreateStoryWithAI.Models;
using System.Diagnostics; // Activity sýnýfý için gerekli

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// appsettings.json dosyasýndan GeminiApi ayarlarýný oku ve kaydet
builder.Services.Configure<GeminiApiSettings>(builder.Configuration.GetSection("GeminiApi"));

// Servis sýnýfýmýzý Dependency Injection konteynerine kaydediyoruz
// AddScoped, her HTTP isteði için yeni bir örnek oluþturulmasýný saðlar.
builder.Services.AddScoped<GeminiStoryService>(); // Doðrudan sýnýfý kaydediyoruz

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();