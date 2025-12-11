using TaskManager.Services;

namespace TaskManager;

class Program
{
    static void Main(string[] args)
    {
        var taskList = new TaskList();
        var invoker = new CommandInvoker();
        var parser = new CommandParser(taskList);

        PrintWelcome();
        PrintHelp();

        bool running = true;
        while (running)
        {
            Console.Write("\n> ");
            var input = Console.ReadLine();

            if (input == null)
            {
                continue;
            }

            var result = parser.Parse(input, out var command);

            switch (result)
            {
                case ParseResult.Command:
                    if (command != null)
                    {
                        invoker.ExecuteCommand(command);
                    }
                    break;

                case ParseResult.Undo:
                    invoker.Undo();
                    break;

                case ParseResult.List:
                    PrintTaskList(taskList);
                    break;

                case ParseResult.Help:
                    PrintHelp();
                    break;

                case ParseResult.Exit:
                    running = false;
                    Console.WriteLine("Nashledanou!");
                    break;

                case ParseResult.Invalid:
                    break;
            }
        }
    }

    static void PrintWelcome()
    {
        Console.WriteLine("=====================================");
        Console.WriteLine("       SPRAVCE UKOLU - Task Manager  ");
        Console.WriteLine("=====================================");
        Console.WriteLine();
    }

    static void PrintHelp()
    {
        Console.WriteLine("Dostupne prikazy:");
        Console.WriteLine("  add <popis>     - Pridat novy ukol");
        Console.WriteLine("  remove <id>     - Odstranit ukol podle ID");
        Console.WriteLine("  complete <id>   - Oznacit ukol jako splneny");
        Console.WriteLine("  undo            - Vratit posledni operaci");
        Console.WriteLine("  list            - Zobrazit vsechny ukoly");
        Console.WriteLine("  help            - Zobrazit tuto napovedu");
        Console.WriteLine("  exit            - Ukoncit program");
    }

    static void PrintTaskList(TaskList taskList)
    {
        Console.WriteLine("\n--- Seznam ukolu ---");
        
        if (!taskList.HasTasks)
        {
            Console.WriteLine("(zadne ukoly)");
            return;
        }

        foreach (var task in taskList.GetAllTasks())
        {
            Console.WriteLine(task);
        }
    }
}
