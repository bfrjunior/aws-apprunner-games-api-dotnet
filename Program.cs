var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var games = new[] { "Call of Duty", "Free Fire", "Doom", "Half Life", "Apex Legends" };

app.MapGet("/", () => "Hello World!");
app.MapGet("/api/games", () => games);

app.Run();