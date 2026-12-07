namespace FantasyArena.Models;

public interface IHero
{
    string Name { get; }
    int Health { get; }
    bool IsAlive { get; }
    int Attack(IHero target);
    int TakeDamage(int damage);
}
