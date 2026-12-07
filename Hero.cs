namespace FantasyArena.Models;

public abstract class Hero : IHero
{
    public string Name { get; }
    public int Health { get; private set; }
    public bool IsAlive => Health > 0;
    protected int BaseDamage { get; }
    public Inventory Inventory { get; } = new();

    protected Hero(string name, int health, int damage)
    {
        Name = name;
        Health = Math.Max(1, health);
        BaseDamage = Math.Max(1, damage);
    }

    public abstract int Attack(IHero target);

    protected virtual int ReduceDamage(int damage) => damage;

    public int TakeDamage(int damage)
    {
        if (!IsAlive || damage <= 0) return 0;
        int actual = Math.Min(Health, Math.Max(1, ReduceDamage(damage)));
        Health -= actual;
        return actual;
    }
}
