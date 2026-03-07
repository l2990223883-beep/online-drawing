using SignalR.Server.Hubs;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();
var app = builder.Build();

//app.MapGet("/", () => "Hello World!");
app.MapHub<DrawHub>("/drawhub");

app.Run();
