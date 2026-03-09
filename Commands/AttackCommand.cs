using RPGBattleSystem.Interfaces;
using RPGBattleSystem.Models;

namespace RPGBattleSystem.Commands;

public class AttackCommand : ICommand
{
    private Player _target;
    private int _damage;

    // När kommandot skapas bestämmer vi VEM som ska bli attackerad och med HUR MYCKET skada
    public AttackCommand(Player target, int damage)
    {
        _target = target;
        _damage = damage;
    }

    public void Execute()
    {
        _target.TakeDamage(_damage);
    }
}