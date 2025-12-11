using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.Commands;

public class AddTaskCommand : ICommand
{
    private readonly TaskList _taskList;
    private readonly TaskItem _task;

    public AddTaskCommand(TaskList taskList, string description)
    {
        _taskList = taskList;
        _task = new TaskItem(description);
    }

    public void Execute()
    {
        _taskList.AddTask(_task);
        Console.WriteLine($"Ukol pridan: {_task}");
    }

    public void Undo()
    {
        _taskList.RemoveTask(_task.Id);
        Console.WriteLine($"Undo: Ukol odstranen: {_task.Description}");
    }
}
