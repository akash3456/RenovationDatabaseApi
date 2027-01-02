using PortableCode.Interfaces;
using RenovationWorker.EventHandlers;
using RenovationWorker.Factories;
using RenovationWorker.Features.Contracts;
using RenovationWorker.Features.Items;
using RenovationWorker.Features.Payments;
using RenovationWorker.Interfaces;
using RenovationWorker.Publishers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//handlers.
builder.Services.AddTransient<IEventHandlerFactory, EventHandlerFactory>();
builder.Services.AddTransient<IEventHandler, AddItemEventHandler>();
builder.Services.AddTransient<IEventHandler, LabourJobFullyPaidEventHandler>();
builder.Services.AddTransient<IEventHandler, ItemPaymentRecordedEventHandler>();
builder.Services.AddTransient<IEventHandler, ContractCreatedEventHandler>();

builder.Services.AddTransient<IAuditEventPublisher, AuditEventPublisher>();


//operation Services
builder.Services.AddHttpClient<AddItemOperation>(
    client =>
{
    client.BaseAddress = new Uri(builder.Configuration["DatabaseApiUrl"]
        ?? throw new InvalidOperationException("Database Url is missing"));
});

builder.Services.AddHttpClient<LabourPaymentRecordedOperation>(
    client =>
{
    client.BaseAddress = new Uri(builder.Configuration["DatabaseApiUrl"]
        ?? throw new InvalidOperationException("Database Url is missing"));
});

builder.Services.AddHttpClient<LabourJobExistsOperation>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["DatabaseApiUrl"] ??
    throw new InvalidOperationException("Database url is missing"));
});

builder.Services.AddHttpClient<ItemPaymentRecordedOperation>(
    client =>
{
    client.BaseAddress = new Uri(builder.Configuration["DatabaseApiUrl"]
        ?? throw new InvalidOperationException("Database Url is missing"));
});

builder.Services.AddHttpClient<AddContractOperation>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["DatabaseApiUrl"] ??
        throw new InvalidOperationException("Database Url is missing"));
});

builder.Services.AddControllers().AddDapr();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDaprClient();
builder.Services.AddHttpClient();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseCloudEvents();
app.MapSubscribeHandler();
app.MapControllers();

app.Run();
