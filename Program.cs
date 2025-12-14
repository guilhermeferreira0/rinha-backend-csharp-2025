
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();

builder.Services.ConfigureHttpJsonOptions(opt =>
{
    opt.SerializerOptions.TypeInfoResolverChain.Insert(0, ConfigJsonSerializerContext.Default);
    opt.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});

builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();

builder.Services.AddHttpClient(nameof(PaymentGateway.Default), c =>
{
    c.BaseAddress = new Uri("http://stone:8080");
});

builder.Services.AddHttpClient(nameof(PaymentGateway.Fallback), c =>
{
    c.BaseAddress = new Uri("http://cielo:8080");
});

var npgsqlConnectionString = builder.Configuration.GetConnectionString("PostgresSQL")
    ?? throw new InvalidOperationException("Database connection string wasn't configured."); ;

var dbSource = NpgsqlDataSource.Create(npgsqlConnectionString);


builder.Services.AddSingleton<NpgsqlDataSource>(dbSource);
builder.Services.AddSingleton<IPaymentRepository, PaymentRepository>();

builder.Services.AddSingleton<MessageQueue<PaymentRequest>>();
builder.Services.AddSingleton<MessageQueue<Payment>>();
builder.Services.AddSingleton<PaymentClient>();

builder.Services.AddHostedService<PaymentServiceProcessorWorker>();
builder.Services.AddHostedService<PaymentServiceInsertWorker>();
builder.Services.AddScoped<PaymentService>();


builder.Services
    .AddFluentMigratorCore()
    .ConfigureRunner(rb => rb
        .AddPostgres()
        .WithGlobalConnectionString(npgsqlConnectionString)
        .ScanIn(typeof(DatabaseInitialConfig).Assembly).For.Migrations()
    )
    .AddLogging(lb => lb.AddFluentMigratorConsole());

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var runner = scope.ServiceProvider.GetRequiredService<IMigrationRunner>();
    runner.MigrateUp();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/api/v1", () => "API Running!");

app.MapPost("/api/v1/payments", async (
    PaymentRequest req,
    MessageQueue<PaymentRequest> reqQueue,
    CancellationToken ct = default) =>
{
    await reqQueue.EnqueueAsync(req, ct);

    return Results.Ok();
});

app.MapGet("/api/v1/payments", (
    PaymentService service, 
    CancellationToken ct = default) => 
{
    return service.FindAll(ct);
});

await app.RunAsync();
