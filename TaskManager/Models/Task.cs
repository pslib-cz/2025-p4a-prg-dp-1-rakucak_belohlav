namespace TaskManager.Models;

public class TaskItem
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }

    public TaskItem(string description)
    {
        Description = description;
        IsCompleted = false;
    }

    public TaskItem(TaskItem other)
    {
        Id = other.Id;
        Description = other.Description;
        IsCompleted = other.IsCompleted;
    }

    public override string ToString()
    {
        string status = IsCompleted ? "[X]" : "[ ]";
        return $"{Id}. {status} {Description}";
    }
}
