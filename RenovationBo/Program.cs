using RenovationBo.Interfaces;
using RenovationBo.Publishers;
using RenovationBo.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddHttpClient();
//add dapr client for publishing events to dapr pubsub. 
builder.Services.AddDaprClient();

builder.Services.AddHttpClient<IPaymentService,PaymentService>(c =>
{
    c.BaseAddress = new Uri(builder.Configuration["DatabaseApiUrl"] ??
    throw new InvalidOperationException("Database Url is missing"));
});

builder.Services.AddHttpClient<IContractService, ContractService>(c =>
{
    c.BaseAddress = new Uri(builder.Configuration["DatabaseApiUrl"] ??
    throw new InvalidOperationException("Database Url is missing"));
});

builder.Services.AddTransient<IItemService,ItemService>();
builder.Services.AddTransient<IItemEventPublisher, ItemEventPublisher>();
builder.Services.AddTransient<IContractCreatedEventPublisher, ContractCreatedEventPublisher>();
builder.Services.AddTransient<IPaymentItemRecordedEventPublisher, ItemPaymentRecordedEventPublisher>();
//builder.WebHost.UseUrls("http://0.0.0.0:8080");
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
