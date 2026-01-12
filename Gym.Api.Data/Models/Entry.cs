using System;
using System.Collections.Generic;

namespace Gym.Api.Data.Models;

public partial class Entry
{
    public long Id { get; set; }

    public DateTime? Date { get; set; }

    public bool? Visited { get; set; }

    public long? WorkoutId { get; set; }

    public virtual Workout? Workout { get; set; }
}
