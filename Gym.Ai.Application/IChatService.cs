using System.ComponentModel;
using Microsoft.Extensions.AI;

namespace Gym.Ai.Application;

public interface IChatService
{
    Task<string> Chat(string query);
    IAsyncEnumerable<string> ChatWithTools();
}

public class ChatService : IChatService
{
    private readonly IChatClient _client;
    private readonly IChatClient _clientWithTools;

    public ChatService(IChatClient client)
    {
        _client = client;
        
        _clientWithTools = new ChatClientBuilder(client).UseFunctionInvocation().Build();
    }
    public async Task<string> Chat(string query)
    {
        var response = await _client.GetResponseAsync(query);
        return response.Text;
    }

    public async IAsyncEnumerable<string> ChatWithTools()
    {
        ChatOptions chatOptions = new()
        {
            Tools = [AIFunctionFactory.Create(GetWeather)]
        };
        
        await foreach (var message in _clientWithTools.GetStreamingResponseAsync("Do I need an umbrella?", chatOptions))
        {
            yield return message.Text;
        }
    }
    
    [Description("Gets the weather")]
    static string GetWeather() => Random.Shared.NextDouble() > 0.5 ? "It's sunny" : "It's raining";
}