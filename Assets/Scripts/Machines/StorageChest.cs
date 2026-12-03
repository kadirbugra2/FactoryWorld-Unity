// FactoryWorld prototipi için yüksek kapasiteli depolama sandığı sınıfı.
using System.Collections.Generic;
using UnityEngine;

public class StorageChest : MachineBase
{
    [Header("Depo Ayarları")]
    [SerializeField] private int maxSlots = 20;
    [SerializeField] private int maxStackSize = 100;

    public override bool TryAddItem(ItemData item, int amount)
    {
        if (item == null || amount <= 0) return false;

        if (!inventory.TryGetValue(item.itemId, out ItemStack stack) || stack == null)
        {
            if (inventory.Count >= maxSlots) return false;
            inventory[item.itemId] = new ItemStack(item, Mathf.Min(amount, maxStackSize));
            return true;
        }

        if (stack.quantity + amount > maxStackSize) return false;
        stack.Add(amount);
        return true;
    }

    public override bool TryRemoveItem(string itemId, int amount, out ItemData removedItem)
    {
        removedItem = null;
        if (string.IsNullOrWhiteSpace(itemId) || amount <= 0) return false;
        if (!inventory.TryGetValue(itemId, out ItemStack stack) || stack == null || stack.quantity < amount) return false;

        removedItem = stack.item;
        stack.Remove(amount);
        if (stack.IsEmpty) inventory.Remove(itemId);
        return true;
    }

    public bool AddItem(ItemData item, int amount) => TryAddItem(item, amount);
    public bool RemoveItem(string itemId, int amount) => TryRemoveItem(itemId, amount, out _);
    public bool HasItem(string itemId, int minAmount = 1) => GetItemQuantity(itemId) >= minAmount;

    public override void Tick()
    {
        // Sandık pasif depodur; Tick içinde aktif üretim/işleme yapmaz.
    }

    private void OnMouseDown()
    {
        Debug.Log("[StorageChest] Sandık tıklandı, envanter paneli açılıyor.");
        if (UIManager.Instance != null)
            UIManager.Instance.ShowMachineDetails(this);
    }

    public override string GetStatus()
    {
        return base.GetStatus() + $" | Slot: {inventory.Count}/{maxSlots}";
    }
}
