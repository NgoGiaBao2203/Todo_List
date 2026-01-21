using System;
using System.Collections.Generic;

namespace TodoList.Repository.Entities;

public partial class User
{
    public int UserId { get; set; }

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public int Role { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
    public virtual ICollection<Category> Categories { get; set; } = new List<Category>();
}
