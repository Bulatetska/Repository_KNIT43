namespace FantasyArena.Models;

public class Weapon
{
    public string Name { get; }
    public int BonusDamage { get; }

    public Weapon(string name, int bonusDamage)
    {
        Name = name;
        BonusDamage = Math.Max(0, bonusDamage);
    }

    public int GetDamage(int baseDamage) => baseDamage + BonusDamage;
}
