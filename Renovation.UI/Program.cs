using Renovation.UI.Components;
using Renovation.UI.Components.Pages.Models;
using Renovation.UI.Components.Pages.Specifications;
using Renovation.UI.Components.Pages.Specifications.Interfaces;
using Renovation.UI.Services;
using RenovationDatabaseApi.Database;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHttpClient(); 
builder.Services.AddMediatR(c =>
    c.RegisterServicesFromAssemblies(typeof(RenovationEventService).Assembly));
builder.Services.AddScoped<RenovationEventService>();

builder.Services.AddDaprClient();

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

app.Run();
