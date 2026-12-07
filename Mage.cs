namespace FantasyArena.Models;

public class Mage : Hero
{
    public int Mana { get; private set; }

    public Mage(string name, int health, int damage, int mana)
        : base(name, health, damage)
    {
        Mana = Math.Max(0, mana);
    }

    public override int Attack(IHero target)
    {
        if (!IsAlive || !target.IsAlive) return 0;
        int damage = Inventory.GetDamage(BaseDamage);
        if (Mana >= 10)
        {
            Mana -= 10;
            damage += 8;
        }
        return target.TakeDamage(damage);
    }
}
