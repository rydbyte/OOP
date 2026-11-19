public enum WeaponCategory {Sword, Axe, Bow, Dagger, Staff, Spear, Hammer, Mace, Crossbow, Wand, Scythe, Halberd, Flail, Whip, Claw, Shield, Greatsword, Katana, Rapier, ThrowingKnife, Other}

public class Weapon
{
    public int id = 0;
    public string name = "";
    public string description = "";
    public double weight = 0.0;
    public WeaponCategory weaponType = WeaponCategory.Sword;
    public TimeSpan attackCooldown = TimeSpan.FromSeconds(1);

    public Weapon(){}
    public Weapon(int id)
    {
        this.id = id;
    }
    public Weapon(int id, string name)
    {
        this.id = id;
        this.name = name;
    }
    public Weapon(int id, string name, string description)
    {
        this.id = id;
        this.name = name;
        this.description = description;
    }

    public TimeSpan GetAttackCooldown() 
    {
        return attackCooldown;
    }
    public int GetCooldownInSeconds()
    {
        int seconds = (int)Math.Round(attackCooldown.TotalSeconds);
        return seconds;
    }
}


    