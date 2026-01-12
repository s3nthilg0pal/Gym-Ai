using System.ClientModel;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using OpenAI;

namespace Gym.Ai.Application;

public static class DependencyInjection
{
    public static void ConfigureServices(this IServiceCollection services)
    {
        services.AddChatClient(options =>
        {
            var apiKey = new ApiKeyCredential("test");
            var clientOptions = new OpenAIClientOptions()
            {
                Endpoint = new Uri($"http://192.168.0.162:1234/v1")
            };

            return new OpenAIClient(apiKey, clientOptions).GetChatClient("qwen/qwen3-4b-thinking-2507").AsIChatClient();
        });

        services.AddScoped<IChatService, ChatService>();
        services.AddScoped<IGymChatService, GymChatService>();
        
    }
}