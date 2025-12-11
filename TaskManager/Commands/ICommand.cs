namespace TaskManager.Commands;

public interface ICommand
{
    void Execute();
    void Undo();
}
