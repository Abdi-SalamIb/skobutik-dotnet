var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Content("<h1>Min .NET-server fungerar!</h1>", "text/html"));

app.Run("http://localhost:5000");

