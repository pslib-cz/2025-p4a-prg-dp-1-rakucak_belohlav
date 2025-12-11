using TaskManager.Services;

namespace TaskManager.Commands;

public class CompleteTaskCommand : ICommand
{
    private readonly TaskList _taskList;
    private readonly int _taskId;
    private bool _previousState;
    private bool _wasSuccessful;

    public CompleteTaskCommand(TaskList taskList, int taskId)
    {
        _taskList = taskList;
        _taskId = taskId;
    }

    public void Execute()
    {
        var task = _taskList.GetTask(_taskId);
        if (task != null)
        {
            _previousState = task.IsCompleted;
            task.IsCompleted = true;
            _wasSuccessful = true;
            Console.WriteLine($"Ukol oznacen jako splneny: {task}");
        }
        else
        {
            _wasSuccessful = false;
            Console.WriteLine($"Chyba: Ukol s ID {_taskId} nebyl nalezen.");
        }
    }

    public void Undo()
    {
        if (_wasSuccessful)
        {
            _taskList.SetTaskCompleted(_taskId, _previousState);
            var task = _taskList.GetTask(_taskId);
            Console.WriteLine($"Undo: Stav ukolu obnoven: {task}");
        }
    }

    public bool WasSuccessful => _wasSuccessful;
}
