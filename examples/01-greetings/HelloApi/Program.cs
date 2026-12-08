using System.Net.Http.Json;

var builder = WebApplication.CreateBuilder(args);
var nameApiUrl = builder.Configuration["NameApi:BaseUrl"] ?? "http://localhost:5001/";
builder.Services.AddHttpClient("name-api", client =>
{
    client.BaseAddress = new Uri(nameApiUrl);
    client.Timeout = TimeSpan.FromSeconds(3);
});

var app = builder.Build();

app.MapGet("/", async (IHttpClientFactory clients, ILogger<Program> logger, CancellationToken cancellationToken) =>
{
    try
    {
        var client = clients.CreateClient("name-api");
        var name = await client.GetFromJsonAsync<NameReply>("/", cancellationToken);
        if (name is null)
            return Results.Problem("Name API returned no name.", statusCode: 502);

        logger.LogInformation("Greeting built for {Name}", name.Name);
        return Results.Ok(new GreetingReply($"Hello, {name.Name}!", Environment.MachineName));
    }
    catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
    {
        logger.LogWarning(ex, "Name API is unavailable");
        return Results.Problem("Name API is unavailable.", statusCode: 502);
    }
});

app.MapGet("/live", () => Results.Ok());
app.MapGet("/ready", () => Results.Ok());

app.Run();

internal sealed record NameReply(string Name);
internal sealed record GreetingReply(string Message, string Pod);
