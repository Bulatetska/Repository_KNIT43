namespace FantasyArena.Models;

public class Inventory
{
    private readonly List<Weapon> weapons = new();
    public Weapon? EquippedWeapon { get; private set; }

    public void AddWeapon(Weapon weapon) => weapons.Add(weapon);

    public bool EquipWeapon(string name)
    {
        Weapon? weapon = weapons.Find(w => w.Name == name);
        if (weapon == null) return false;
        EquippedWeapon = weapon;
        return true;
    }

    public int GetDamage(int baseDamage)
    {
        return EquippedWeapon?.GetDamage(baseDamage) ?? baseDamage;
    }
}
