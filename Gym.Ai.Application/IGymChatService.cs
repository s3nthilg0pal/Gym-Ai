using System.ComponentModel;
using Gym.Api.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;

namespace Gym.Ai.Application;

public interface IGymChatService
{
    IAsyncEnumerable<string> ChatWithGymData(string query);
}

public class GymChatService : IGymChatService
{
    private readonly IChatClient _client;
    private readonly AppDbContext _dbContext;
    private readonly IChatClient _clientWithTools;
    

    public GymChatService(IChatClient client, AppDbContext dbContext)
    {
        _client = client;
        _dbContext = dbContext;
        _clientWithTools = new ChatClientBuilder(client).UseFunctionInvocation().Build();
    }
    
    
    public async IAsyncEnumerable<string> ChatWithGymData(string query)
    {
        ChatOptions chatOptions = new()
        {
            Tools = [
                AIFunctionFactory.Create(GetGymGoal), 
                AIFunctionFactory.Create(GetGymCheckinDates)
            ]
        };
        await foreach (var message in _clientWithTools.GetStreamingResponseAsync(query, chatOptions))
        {
            yield return message.Text;
        }
    }

    [Description("Get gym goal")]
    private GoalDto GetGymGoal()
    {
        var goal = _dbContext.Goals.Include(goal => goal.Milestones).FirstOrDefault();
        var dto = new GoalDto()
        {
            Goal = goal.Value.Value,
            Milestones = goal.Milestones.Select(milestone => new MilestoneDto()
            {
                Name = milestone.Name,
                Target = milestone.Target.Value
            })
        };
        return dto;
    }
    
    [Description("Get gym checkins dates")]
    private async Task<IEnumerable<DateTime>> GetGymCheckinDates()
    {
        var gymEnties = await _dbContext.Entries.Select(e => e.Date.Value).ToListAsync();
        return gymEnties;
    }
}

internal record GoalProgressDto
{
    public IEnumerable<DateTime> GymEnties  { get; set; }
}

internal record GoalDto
{
    public long Goal { get; set; }
    public IEnumerable<MilestoneDto> Milestones { get; set; }
}

internal record MilestoneDto
{
    public string Name { get; set; }
    public long Target { get; set; }
}