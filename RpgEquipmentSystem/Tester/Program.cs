using RpgEquipment.Equipment;

partial class Program
{
    static void Main()
    {
        Weapon weaponn = new()
        {
            weight = 3.5,
            value = 12.50m,
            createdAt = DateTime.UtcNow
        };

        Weapon weaponnn = new()
        {
            weight = 1,
            value = 8.00m,
            createdAt = DateTime.UtcNow
        };

        Weapon weaponnnn = new()
        {
            weight = 2.25,
            value = 15.00m,
            createdAt = DateTime.UtcNow
        };

        Inventory inv = new();
        inv.Add(weapon: weaponn);
        inv.Add(weapon: weaponnn);
        inv.Add(weapon: weaponnnn);

        Sword sword = new(100);
        sword.name = "Knight Sword";
        sword.SwordType = SwordType.GreatSword;

        EquipmentSet set = new(200) { BonusPerWeapon = 5 };

        Inventory Inventory = new();
        Inventory.Add(new Weapon());
        Inventory.Add(new Weapon());
        set.AttachInventory(Inventory);
        set.ToggleActive();

        set.AttachInventory(inv);

        inv.Add(new Weapon());

        Console.WriteLine(set.TotalBonus);
    }
}
