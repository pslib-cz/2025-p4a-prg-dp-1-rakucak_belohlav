using TaskManager.Models;

namespace TaskManager.Services;

public class TaskList
{
    private readonly List<TaskItem> _tasks = new();
    private int _nextId = 1;

    public void AddTask(TaskItem task)
    {
        task.Id = _nextId++;
        _tasks.Add(task);
    }

    public void AddTaskWithId(TaskItem task)
    {
        _tasks.Add(task);
        if (task.Id >= _nextId)
        {
            _nextId = task.Id + 1;
        }
    }

    public TaskItem? RemoveTask(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task != null)
        {
            _tasks.Remove(task);
        }
        return task;
    }

    public TaskItem? GetTask(int id)
    {
        return _tasks.FirstOrDefault(t => t.Id == id);
    }

    public bool CompleteTask(int id)
    {
        var task = GetTask(id);
        if (task != null)
        {
            task.IsCompleted = true;
            return true;
        }
        return false;
    }

    public bool UncompleteTask(int id)
    {
        var task = GetTask(id);
        if (task != null)
        {
            task.IsCompleted = false;
            return true;
        }
        return false;
    }

    public void SetTaskCompleted(int id, bool isCompleted)
    {
        var task = GetTask(id);
        if (task != null)
        {
            task.IsCompleted = isCompleted;
        }
    }

    public IReadOnlyList<TaskItem> GetAllTasks()
    {
        return _tasks.AsReadOnly();
    }

    public bool HasTasks => _tasks.Count > 0;
}
