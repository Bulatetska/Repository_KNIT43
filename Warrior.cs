namespace FantasyArena.Models;

public class Warrior : Hero
{
    public int Armor { get; }

    public Warrior(string name, int health, int damage, int armor)
        : base(name, health, damage)
    {
        Armor = Math.Max(0, armor);
    }

    public override int Attack(IHero target)
    {
        if (!IsAlive) return 0;
        return target.TakeDamage(Inventory.GetDamage(BaseDamage));
    }

    protected override int ReduceDamage(int damage) => damage - Armor;
}
