using PortableCode.Interfaces;
using RenovationAuditWorker.Factories;
using RenovationAuditWorker.Features;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers().AddDapr();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//Event handlers
builder.Services.AddTransient<IEventHandlerFactory, EventHandlerFactory>();
builder.Services.AddTransient<IEventHandler, RenovationAuditWorker.EventHandlers.StartedAuditEventHandler>();
builder.Services.AddTransient<IEventHandler, RenovationAuditWorker.EventHandlers.SucceededAuditEventHandler>();
builder.Services.AddTransient<IEventHandler, RenovationAuditWorker.EventHandlers.FailedAuditEventHandler>();

builder.Services.AddHttpClient<AuditEvent>("AuditEvent", c =>
{
    c.BaseAddress = new Uri(builder.Configuration["DatabaseApiUrl"]
     ?? throw new InvalidOperationException("Database Url is missing"));
});


builder.Services.AddDaprClient();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
//made it into a subscriber service.
app.UseAuthorization();
app.UseCloudEvents();
app.MapSubscribeHandler();
app.MapControllers();

app.Run();
