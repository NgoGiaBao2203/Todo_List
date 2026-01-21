using System;
using System.Collections.Generic;

namespace TodoList.Repository.Entities;

public partial class Task
{
    public int TaskId { get; set; }

    public string TaskName { get; set; } = null!;

    public string? Description { get; set; }

    public string? Status { get; set; }

    public DateTime? Deadline { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CategoryId { get; set; }

    public int UserId { get; set; }

    public virtual Category? CategoryName { get; set; }

    public virtual User User { get; set; } = null!;

    //public string? CategoryActualName => CategoryName?.CategoryName;
}
