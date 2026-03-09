using RPGBattleSystem.Interfaces;
using RPGBattleSystem.Models;

namespace RPGBattleSystem.Commands;

public class DefendCommand : ICommand
{
    private Player _player;

    public DefendCommand(Player player)
    {
        _player = player;
    }

    public void Execute()
    {
        _player.Defend();
    }
}