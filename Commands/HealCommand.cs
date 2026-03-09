using RPGBattleSystem.Interfaces;
using RPGBattleSystem.Models;

namespace RPGBattleSystem.Commands;

public class HealCommand : ICommand
{
    private Player _target;
    private int _healAmount;

    public HealCommand(Player target, int healAmount)
    {
        _target = target;
        _healAmount = healAmount;
    }

    public void Execute()
    {
        _target.Heal(_healAmount);
    }
}