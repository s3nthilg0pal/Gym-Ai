using System;
using System.Collections.Generic;

namespace Gym.Api.Data.Models;

public partial class Workout
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Entry> Entries { get; set; } = new List<Entry>();
}
