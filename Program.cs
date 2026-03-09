using System;
using RPGBattleSystem.Models;
using RPGBattleSystem.Controllers;
using RPGBattleSystem.Commands;

namespace RPGBattleSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("⚔️ Välkommen till RPG Battle Arena! ⚔️\n");

            // 1. Skapa karaktärerna
            Player hero = new Player("Hjälten", 100);
            Player monster = new Player("Draken", 200);

            // 2. Skapa vår Invoker (som hanterar kommandona)
            GameController controller = new GameController();

            // 3. Nu skickar vi handlingar som objekt istället för att anropa metoder direkt
            Console.WriteLine("Striden börjar...");

            controller.ExecuteAction(new AttackCommand(monster, 25)); // Hjälten anfaller draken
            controller.ExecuteAction(new DefendCommand(hero));        // Hjälten försvarar sig
            controller.ExecuteAction(new AttackCommand(monster, 40)); // Hjälten anfaller med en kritisk träff
            controller.ExecuteAction(new HealCommand(hero, 20));      // Hjälten dricker en dryck

            // 4. Testa replay-funktionen (ska spela upp Defend, Attack 40, och Heal igen)
            controller.ReplayLast(3);

            Console.ReadLine();
        }
    }
}