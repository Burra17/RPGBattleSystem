using RPGBattleSystem.Interfaces;

namespace RPGBattleSystem.Controllers;

public class GameController
{
    // Här sparar vi alla handlingar som sker i striden
    private List<ICommand> _commandHistory = new List<ICommand>();

    public void ExecuteAction(ICommand command)
    {
        command.Execute();           // Utför själva handlingen
        _commandHistory.Add(command); // Spara den i vår historik
    }

    // Extrakravet: Spela upp de senaste X kommandona igen
    public void ReplayLast(int count)
    {
        Console.WriteLine($"\n--- 🎬 REPLAY: Spelar upp de senaste {count} dragen ---");

        // System.Linq ger oss metoden "TakeLast" som är perfekt för detta
        var commandsToReplay = _commandHistory.TakeLast(count).ToList();

        if (commandsToReplay.Count == 0)
        {
            Console.WriteLine("Det finns inga drag att spela upp.");
            return;
        }

        foreach (var command in commandsToReplay)
        {
            command.Execute();
        }
        Console.WriteLine("--- 🎬 REPLAY SLUT ---\n");
    }
}