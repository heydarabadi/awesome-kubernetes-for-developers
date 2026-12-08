var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Ok(new NameReply("Ada")));
app.MapGet("/live", () => Results.Ok());
app.MapGet("/ready", () => Results.Ok());

app.Run();

internal sealed record NameReply(string Name);
