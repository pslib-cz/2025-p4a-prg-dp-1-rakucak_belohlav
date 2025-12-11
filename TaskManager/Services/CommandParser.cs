using TaskManager.Commands;

namespace TaskManager.Services;

public enum ParseResult
{
    Command,
    Undo,
    List,
    Help,
    Exit,
    Invalid
}

public class CommandParser
{
    private readonly TaskList _taskList;

    public CommandParser(TaskList taskList)
    {
        _taskList = taskList;
    }

    public ParseResult Parse(string input, out ICommand? command)
    {
        command = null;

        if (string.IsNullOrWhiteSpace(input))
        {
            return ParseResult.Invalid;
        }

        var parts = input.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        var commandName = parts[0].ToLower();
        var argument = parts.Length > 1 ? parts[1] : string.Empty;

        switch (commandName)
        {
            case "add":
            case "pridat":
                if (string.IsNullOrWhiteSpace(argument))
                {
                    Console.WriteLine("Chyba: Zadejte popis ukolu. Pouziti: add <popis>");
                    return ParseResult.Invalid;
                }
                command = new AddTaskCommand(_taskList, argument);
                return ParseResult.Command;

            case "remove":
            case "odstranit":
                if (!int.TryParse(argument, out int removeId))
                {
                    Console.WriteLine("Chyba: Zadejte platne ID ukolu. Pouziti: remove <id>");
                    return ParseResult.Invalid;
                }
                command = new RemoveTaskCommand(_taskList, removeId);
                return ParseResult.Command;

            case "complete":
            case "splnit":
                if (!int.TryParse(argument, out int completeId))
                {
                    Console.WriteLine("Chyba: Zadejte platne ID ukolu. Pouziti: complete <id>");
                    return ParseResult.Invalid;
                }
                command = new CompleteTaskCommand(_taskList, completeId);
                return ParseResult.Command;

            case "undo":
            case "zpet":
                return ParseResult.Undo;

            case "list":
            case "seznam":
                return ParseResult.List;

            case "help":
            case "napoveda":
                return ParseResult.Help;

            case "exit":
            case "konec":
                return ParseResult.Exit;

            default:
                Console.WriteLine($"Neznamy prikaz: {commandName}. Napiste 'help' pro zobrazeni napovedy.");
                return ParseResult.Invalid;
        }
    }
}
