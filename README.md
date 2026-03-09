# RPG Battle System - Command Pattern

En övning som demonstrerar **Command-mönstret** (Command Pattern) genom ett enkelt RPG-stridssystem i C#.

## Vad är Command Pattern?

Command-mönstret kapslar in en handling (request) som ett objekt. Detta gör det möjligt att:

- **Frikoppla** avsändaren (den som begär en handling) från mottagaren (den som utför den)
- **Spara historik** över utförda kommandon
- **Spela om** (replay) eller ångra (undo) tidigare handlingar
- **Lägga till nya kommandon** utan att ändra befintlig kod (Open/Closed Principle)

## Projektstruktur

```
RPGBattleSystem/
├── Interfaces/
│   └── ICommand.cs          # Command-interfacet
├── Commands/
│   ├── AttackCommand.cs      # Konkret kommando: Attack
│   ├── DefendCommand.cs      # Konkret kommando: Försvar
│   └── HealCommand.cs        # Konkret kommando: Healing
├── Models/
│   └── Player.cs             # Mottagare (Receiver)
├── Controllers/
│   └── GameController.cs     # Invoker - kör och sparar kommandon
└── Program.cs                # Klientkod
```

## Roller i mönstret

### 1. Command Interface (`ICommand`)

```csharp
public interface ICommand
{
    void Execute();
}
```

Definierar kontraktet som alla kommandon måste följa - en enda metod: `Execute()`.

### 2. Concrete Commands (`AttackCommand`, `DefendCommand`, `HealCommand`)

Varje kommando kapslar in **vad** som ska göras, **vem** som påverkas och **med vilka parametrar**.

```csharp
// Kommandot vet vem som ska attackeras och hur mycket skada
public class AttackCommand : ICommand
{
    private readonly Player _target;
    private readonly int _damage;

    public AttackCommand(Player target, int damage) { ... }

    public void Execute() => _target.TakeDamage(_damage);
}
```

Notera att kommandot håller en referens till mottagaren (`Player`) och all data som behövs.

### 3. Receiver (`Player`)

Modellen som faktiskt utför arbetet. Spelaren vet hur man tar skada, försvarar sig och healar - men vet **inget** om kommandosystemet.

```csharp
public class Player
{
    public void TakeDamage(int damage) { ... }
    public void Defend() { ... }
    public void Heal(int amount) { ... }
}
```

### 4. Invoker (`GameController`)

Tar emot kommandon, kör dem och sparar historik. Invoker vet **inte** vilken typ av kommando som körs - den ser bara `ICommand`.

```csharp
public class GameController
{
    private readonly List<ICommand> _commandHistory = new();

    public void ExecuteAction(ICommand command)
    {
        command.Execute();
        _commandHistory.Add(command);
    }

    public void ReplayLast(int count) { ... }
}
```

## Flödet

```
Program.cs (Klient)
    │
    ├── Skapar Player-objekt (hero, dragon)
    ├── Skapar GameController (Invoker)
    │
    ├── Skapar kommandon:
    │   ├── new AttackCommand(dragon, 30)
    │   ├── new DefendCommand(hero)
    │   └── new HealCommand(hero, 20)
    │
    └── Skickar kommandon till GameController:
        ├── controller.ExecuteAction(attack)   → dragon.TakeDamage(30)
        ├── controller.ExecuteAction(defend)   → hero.Defend()
        ├── controller.ExecuteAction(heal)     → hero.Heal(20)
        │
        └── controller.ReplayLast(3)           → Spelar om de 3 senaste
```

## Varför Command Pattern här?

| Utan Command Pattern | Med Command Pattern |
|---|---|
| `dragon.TakeDamage(30)` anropas direkt | Handlingen sparas som objekt och kan köas, loggas, spelas om |
| Svårt att lägga till undo/replay | `ReplayLast()` finns redan tack vare historik |
| Stridssystemet är hårt kopplat till specifika metoder | `GameController` hanterar alla kommandon via `ICommand` |
| Nya handlingar kräver ändringar i befintlig kod | Lägg till en ny klass som implementerar `ICommand` |

## Köra projektet

```bash
dotnet run
```
