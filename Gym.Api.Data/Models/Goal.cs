using System;
using System.Collections.Generic;

namespace Gym.Api.Data.Models;

public partial class Goal
{
    public long Id { get; set; }

    public long? Value { get; set; }

    public virtual ICollection<Milestone> Milestones { get; set; } = new List<Milestone>();
}
