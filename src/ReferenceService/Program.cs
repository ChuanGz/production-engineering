using System.Diagnostics;
using System.Diagnostics.Metrics;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();
var app = builder.Build();

var activitySource = new ActivitySource("ProductionEngineering.ReferenceService");
var meter = new Meter("ProductionEngineering.ReferenceService");
var requestCount = meter.CreateCounter<long>("critical_flow_requests");
var failures = meter.CreateCounter<long>("critical_flow_failures");
var duration = meter.CreateHistogram<double>("critical_flow_duration_ms");

app.Use(async (context, next) =>
{
    var correlationId = context.Request.Headers["X-Correlation-ID"].FirstOrDefault();
    correlationId = string.IsNullOrWhiteSpace(correlationId)
        ? Guid.NewGuid().ToString("N")
        : correlationId;
    context.TraceIdentifier = correlationId;
    context.Response.Headers["X-Correlation-ID"] = correlationId;
    await next();
});

app.MapHealthChecks("/health");
app.MapGet("/critical-flow", async (
    int delayMs,
    string? failure,
    HttpContext context,
    ILogger<Program> logger,
    CancellationToken cancellationToken) =>
{
    var stopwatch = Stopwatch.StartNew();
    using var activity = activitySource.StartActivity("critical-flow");
    activity?.SetTag("correlation.id", context.TraceIdentifier);
    requestCount.Add(1);

    try
    {
        if (delayMs is < 0 or > 5000)
        {
            return Results.BadRequest(new { error = "delayMs must be between 0 and 5000" });
        }

        if (delayMs > 0)
        {
            await Task.Delay(delayMs, cancellationToken);
        }

        if (failure == "error")
        {
            failures.Add(1, new KeyValuePair<string, object?>("kind", "dependency"));
            logger.LogWarning(
                "Dependency failure for correlation {CorrelationId}",
                context.TraceIdentifier);
            return Results.Problem("Controlled dependency failure.", statusCode: 503);
        }

        return Results.Ok(new CriticalFlowResponse(
            context.TraceIdentifier,
            "completed",
            DateTimeOffset.UtcNow));
    }
    finally
    {
        duration.Record(stopwatch.Elapsed.TotalMilliseconds);
    }
});

app.Run();

public sealed record CriticalFlowResponse(
    string CorrelationId,
    string Outcome,
    DateTimeOffset CompletedAt);

public partial class Program;
