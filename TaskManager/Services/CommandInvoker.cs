using TaskManager.Commands;

namespace TaskManager.Services;

public class CommandInvoker
{
    private readonly Stack<ICommand> _history = new();

    public void ExecuteCommand(ICommand command)
    {
        command.Execute();
        _history.Push(command);
    }

    public bool Undo()
    {
        if (_history.Count > 0)
        {
            var command = _history.Pop();
            command.Undo();
            return true;
        }

        Console.WriteLine("Zadna operace k vraceni.");
        return false;
    }

    public bool CanUndo => _history.Count > 0;

    public int HistoryCount => _history.Count;
}
