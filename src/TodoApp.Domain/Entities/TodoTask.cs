using TodoApp.Domain.Enums;
namespace TodoApp.Domain.Entities;

public class TodoTask
{
    public Guid Id { get; }

    public string Title { get; private set; }

    public string? Description { get; private set; }

    public TodoStatus Status { get; private set; }

    public TodoPriority Priority { get; private set; }

    public DateTimeOffset CreatedAt { get; }

    public DateOnly? DueDate { get; private set; }

    public TimeOnly? DueTime { get; private set; }

    public TodoTask(string title,
      string? description = null,
      DateOnly? dueDate = null,
      TimeOnly? dueTime = null)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException(
              "Task title cannot be empty.",
              nameof(title));
        }

        if (dueTime.HasValue && !dueDate.HasValue)
        {
            throw new ArgumentException(
              "A due time cannot be specified without a due date.",
               nameof(dueTime));
        }


        Id = Guid.NewGuid();
        Title = title.Trim();

        if (!string.IsNullOrWhiteSpace(description))
        {
            Description = description.Trim();
        }
        else
        {
            Description = null;
        }

        Status = TodoStatus.Pending;
        Priority = TodoPriority.Medium;
        CreatedAt = DateTimeOffset.UtcNow;

        DueDate = dueDate;
        DueTime = dueTime;
    }

    public void UpdateDetails(string title, string? description)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException(
                "Task title cannot be empty.",
                nameof(title));
        }

        string normalizedTitle = title.Trim();

        string? normalizedDescription = null;

        if (!string.IsNullOrWhiteSpace(description))
        {
            normalizedDescription = description.Trim();
        }

        Title = normalizedTitle;
        Description = normalizedDescription;

    }

    public void ChangeStatus(TodoStatus status)
    {
        if (!Enum.IsDefined(status))
        {
            throw new ArgumentException(
                "Invalid task status.",
                nameof(status));
        }

        Status = status;

    }

}

