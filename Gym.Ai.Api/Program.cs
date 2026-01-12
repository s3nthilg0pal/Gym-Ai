using Gym.Ai.Application;
using Gym.Api.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Gym.Ai.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddAuthorization();
        builder.Services.ConfigureServices();
        builder.Services.AddControllers();

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("AppDb")));

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        var summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        app.MapGet("/weatherforecast", (HttpContext httpContext) =>
            {
                var forecast = Enumerable.Range(1, 5).Select(index =>
                        new WeatherForecast
                        {
                            Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                            TemperatureC = Random.Shared.Next(-20, 55),
                            Summary = summaries[Random.Shared.Next(summaries.Length)]
                        })
                    .ToArray();
                return forecast;
            })
            .WithName("GetWeatherForecast");
        
        app.MapGet("/health", async (AppDbContext dbContext) =>
            {
                var canConnect = await dbContext.Database.CanConnectAsync();
                return Results.Ok(canConnect);
            })
            .WithName("HealthCheck");
        
        app.MapGet("/ai/test", async (IChatService service) =>
            {
                var canConnect = await service.Chat("What came first? Chicken or egg?");
                return Results.Ok(new {result = canConnect});
            })
            .WithName("AiHealthCheck");
        
        app.MapGet("/ai/tools/test", async (HttpContext ctx,IChatService service) =>
            {
                ctx.Response.Headers.ContentType = "text/plain; charset=utf-8";

                await foreach (var token in service.ChatWithTools())
                {
                    await ctx.Response.WriteAsync(token);
                    await ctx.Response.Body.FlushAsync();
                }
            })
            .WithName("AiToolsHealthCheck");
        
        app.MapGet("/ai/gym/chat", async (string query, HttpContext ctx,IGymChatService service) =>
            {
                ctx.Response.Headers.ContentType = "text/plain; charset=utf-8";

                await foreach (var token in service.ChatWithGymData(query))
                {
                    await ctx.Response.WriteAsync(token);
                    await ctx.Response.Body.FlushAsync();
                }
            })
            .WithName("GymGeneralQuery");

        app.Run();
    }
}