using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace Hahn.CleanArch.Domain.Tasks;
using System.Threading.Tasks;
using Hahn.CleanArch.Domain.Common;


public class TodoTask : Entity
{
    public string Title { get; private set; }
    public string? Description { get; private set; }
    public TaskPriority Priority { get; private set; }
    public TaskStatus Status { get; private set; } = TaskStatus.Todo;
    public DateTime? DueDate { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    private TodoTask() { } // EF
    public TodoTask(string title, string? description, TaskPriority priority, DateTime? dueDate)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title required");
        Title = title.Trim(); Description = description?.Trim(); Priority = priority; DueDate = dueDate;
    }
    public void Update(string? title, string? description, TaskPriority? priority, DateTime? dueDate)
    {
        if (!string.IsNullOrWhiteSpace(title)) Title = title.Trim();
        Description = description?.Trim();
        if (priority.HasValue) Priority = priority.Value;
        DueDate = dueDate;
    }
    public void ChangeStatus(TaskStatus status)
    {
        Status = status;
        if (status == TaskStatus.Done) AddDomainEvent(new TaskCompletedEvent(Id));
    }

    public void ChangeStatus(System.Threading.Tasks.TaskStatus status)
    {
        throw new NotImplementedException();
    }
}

