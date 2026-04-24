
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors();
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();
app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};
app.MapGet("/api/hello", () => new
{
    Message = "Привет я тво первый api",
    Date = DateTime.Now
}).WithName("/api/hello");

var products = new List<MySimpleApi.Product> {
    new() { Id = 1, Name = "Mouse", Price = 100, Category = "Tech" },
    new() { Id = 2, Name = "Keyboard", Price = 200, Category = "Tech" },
    new() { Id = 3, Name = "Book", Price = 300, Category = "Literature" },
};
app.MapGet("/api/products", () => products);

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
