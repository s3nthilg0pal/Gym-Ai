using System;
using System.Collections.Generic;

namespace Gym.Api.Data.Models;

public partial class TodoList
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string ColourCode { get; set; } = null!;

    public DateTime Created { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime LastModified { get; set; }

    public string? LastModifiedBy { get; set; }

    public virtual ICollection<TodoItem> TodoItems { get; set; } = new List<TodoItem>();
}
