namespace FantasyArena.Models;

public class BattleArena
{
    public IHero StartDuel(IHero hero1, IHero hero2)
    {
        if (ReferenceEquals(hero1, hero2) || !hero1.IsAlive || !hero2.IsAlive)
            throw new ArgumentException("Для бою потрібні два живі різні герої.");

        int round = 1;
        Console.WriteLine($"Бій: {hero1.Name} проти {hero2.Name}");
        while (hero1.IsAlive && hero2.IsAlive)
        {
            Console.WriteLine($"\nРаунд {round++}");
            PrintAttack(hero1, hero2);
            if (hero2.IsAlive) PrintAttack(hero2, hero1);
        }
        IHero winner = hero1.IsAlive ? hero1 : hero2;
        Console.WriteLine($"\nПереможець: {winner.Name}. Здоров'я: {winner.Health}");
        return winner;
    }

    private void PrintAttack(IHero attacker, IHero target)
    {
        int damage = attacker.Attack(target);
        Console.WriteLine($"{attacker.Name} атакує {target.Name}: {damage} шкоди.");
        Console.WriteLine($"Здоров'я {target.Name}: {target.Health}");
    }
}
