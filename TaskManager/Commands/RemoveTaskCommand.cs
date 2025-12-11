using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.Commands;

public class RemoveTaskCommand : ICommand
{
    private readonly TaskList _taskList;
    private readonly int _taskId;
    private TaskItem? _removedTask;

    public RemoveTaskCommand(TaskList taskList, int taskId)
    {
        _taskList = taskList;
        _taskId = taskId;
    }

    public void Execute()
    {
        var task = _taskList.GetTask(_taskId);
        if (task != null)
        {
            _removedTask = new TaskItem(task);
            _taskList.RemoveTask(_taskId);
            Console.WriteLine($"Ukol odstranen: {_removedTask}");
        }
        else
        {
            Console.WriteLine($"Chyba: Ukol s ID {_taskId} nebyl nalezen.");
        }
    }

    public void Undo()
    {
        if (_removedTask != null)
        {
            _taskList.AddTaskWithId(_removedTask);
            Console.WriteLine($"Undo: Ukol obnoven: {_removedTask}");
        }
    }

    public bool WasSuccessful => _removedTask != null;
}
