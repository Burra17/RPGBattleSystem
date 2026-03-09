namespace RPGBattleSystem.Models;

public class Player
{
    // Attribut för spelare
    public string Name { get; private set; } 
    public int Health { get; private set; }

    public Player(string name, int health)
    {
        Name = name;
        Health = health;
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        Console.WriteLine($"{Name} tar {damage} i skada! (HP kvar: {Health})");
    }

    public void Heal(int amount)
    {
        Health += amount;
        Console.WriteLine($"{Name} dricker en brygd och helar {amount} HP! (HP kvar: {Health})");
    }

    public void Defend()
    {
        Console.WriteLine($"{Name} höjer sin sköld och förbereder sig för nästa slag!");
    }
}