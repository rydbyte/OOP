namespace RpgEquipment.Interfaces;

public interface IInventoryHolder
{
    bool HasWeapons();
    void AttachInventory(global::Inventory inventory);
    void DetachInventory();
    global::Inventory? Inventory { get; }
}