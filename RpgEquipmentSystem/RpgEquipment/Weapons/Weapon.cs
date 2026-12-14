public enum WeaponCategory {Sword, Axe, Bow, Dagger, Staff, Spear, Hammer, Mace, Crossbow, Wand, Scythe, Halberd, Flail, Whip, Claw, Shield, Greatsword, Katana, Rapier, ThrowingKnife, Other}

public class Weapon : Equipment
{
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

    public TimeSpan GetAttackCooldown()  => attackCooldown;
    public int GetCooldownInSeconds() => (int)Math.Round(attackCooldown.TotalSeconds);
    public override string DescribeAbility() => "Weapon has no special ability";

}


    