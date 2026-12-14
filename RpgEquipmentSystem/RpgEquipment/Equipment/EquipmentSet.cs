using RpgEquipment.Interfaces;

namespace RpgEquipment.Equipment;

public class EquipmentSet : global::Equipment, IInventoryHolder, ISetBonus
{
    private Inventory? inventory;
    private int bonusPerWeapon;
    private int requiredWeapons;
    private bool isActive;

    public EquipmentSet(int id)
    {
        this.id = id;
        requiredWeapons = 3;
    }

    public bool HasWeapons() => inventory != null && inventory.Count > 0;

    public void AttachInventory(Inventory inventory)
    {
        this.inventory = inventory;
    }

    public void DetachInventory() => inventory = null;

    public Inventory? Inventory => inventory;

    public int BonusPerWeapon
    {
        get => bonusPerWeapon;
        set => bonusPerWeapon = value;
    }

    public int RequiredWeapons
    {
        get => requiredWeapons;
        set => requiredWeapons = value;
    }

    public bool IsActive => isActive;

    public int TotalBonus => isActive && inventory != null && inventory.Count >= requiredWeapons ? inventory.Count * bonusPerWeapon : 0;

    public string GetBonusInfo() => $"Set bonus: {TotalBonus}.";

    public override string DescribeAbility() =>
        isActive ? GetBonusInfo() : "Equipment set is not active.";

    public void ToggleActive() => isActive = !isActive;
}