using AccountsReceivable.Web.Components;
using MudBlazor.Services;
using Microsoft.EntityFrameworkCore;
using AccountsReceivable.Core.Interfaces;
using AccountsReceivable.Infrastructure.Data;
using AccountsReceivable.Infrastructure.Repositories;
using AccountsReceivable.Infrastructure.Services;
using AccountsReceivable.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add MudBlazor services
builder.Services.AddMudServices();

// Configure Entity Framework with In-Memory Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("AccountsReceivableDB"));

// Register repositories
builder.Services.AddScoped<IInvoiceRepository, InvoiceRepository>();

// Register services
builder.Services.AddScoped<ICurrencyService, UnreliableCurrencyService>();
builder.Services.AddScoped<PreferencesService>();

// Configure HttpClient for API calls - must be after ICurrencyService registration
builder.Services.AddHttpClient<InvoiceService>(client =>
{
    var apiPort = Environment.GetEnvironmentVariable("ApiPort") ?? "5000";
    client.BaseAddress = new Uri($"http://localhost:{apiPort}/api/");
    Console.WriteLine($"Configured HttpClient with BaseAddress: http://localhost:{apiPort}/api/");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Seed the database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await SeedData.InitializeAsync(context);
}

app.Run();
