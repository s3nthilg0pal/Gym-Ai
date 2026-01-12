using System;
using System.Collections.Generic;

namespace Gym.Api.Data.Models;

public partial class Milestone
{
    public long Id { get; set; }

    public long? GoalId { get; set; }

    public long? Target { get; set; }

    public string? Name { get; set; }

    public virtual Goal? Goal { get; set; }
}
