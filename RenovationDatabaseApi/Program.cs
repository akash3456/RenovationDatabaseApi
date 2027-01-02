using RenovationDatabaseApi.Commands;
using RenovationDatabaseApi.Database;
using RenovationDatabaseApi.Factories;
using RenovationDatabaseApi.Interfaces;
using RenovationDatabaseApi.Queries;
using System.Text.Json.Serialization.Metadata;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(c => c.JsonSerializerOptions.TypeInfoResolverChain.Add(new DefaultJsonTypeInfoResolver()));


builder.Services.AddTransient<ISQLCommandHandlerFactory, SQLCommandHandlerFactory>();
builder.Services.AddTransient<ISQLQueryHandlerFactory, SQLQueryHandlerFactory>();
builder.Services.AddTransient<ISQLQueryHandler, GetRoomSpendSummaryQueryHandler>();
builder.Services.AddTransient<ISQLQueryHandler, GetPaymentSummariesQueryHandler>();
builder.Services.AddTransient<ISQLQueryHandler, LabourJobExistsQueryHandler>();
builder.Services.AddTransient<ISQLQueryHandler, GetPaymentHistoryQueryHandler>();
builder.Services.AddTransient<ISQLQueryHandler, GetContractsQueryHandler>();

builder.Services.AddTransient<ISQLCommandHandler, AddItemCommandHandler>();
builder.Services.AddTransient<ISQLCommandHandler, ItemPaymentRecordedCommandHandler>();
builder.Services.AddTransient<ISQLCommandHandler, AddLabourPaymentRecordedCommandHandler>();
builder.Services.AddTransient<ISQLCommandHandler, AddAuditEventCommandHandler>();
builder.Services.AddTransient<ISQLCommandHandler,AddSupplierCommandHandler>();
builder.Services.AddTransient<ISQLCommandHandler, UpdateLabourPaymentRecordedCommandHandler>();
builder.Services.AddTransient<ISQLCommandHandler, AddContractCommandHandler>();

builder.Services.AddSingleton<RenovationDbContext>();

// Register authentication services on IServiceCollection
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

builder.Logging.AddConsole();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Remove app.AddAuthentication(); -- not valid on WebApplication

app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

app.Run();
