using Renovation.UI.Components;
using Renovation.UI.Handlers.Exception;
using Renovation.UI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHttpClient(); 
builder.Services.AddMediatR(c =>
    c.RegisterServicesFromAssemblies(typeof(RenovationEventService).Assembly));
builder.Services.AddScoped<RenovationEventService>();
builder.Services.AddExceptionHandler<RenovationExceptionHandler>();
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
