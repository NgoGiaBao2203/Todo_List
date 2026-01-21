using System;
using System.Collections.Generic;

namespace TodoList.Repository.Entities;

public partial class Category
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;
    public int? UserId { get; set; }
    public virtual User? User { get; set; }

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();

    public override string ToString()
    {

        return CategoryName;
    }
}