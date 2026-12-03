// FactoryWorld prototipi için tüm makinelerin ortak davranışlarını taşıyan soyut temel sınıf.
using System.Collections.Generic;
using UnityEngine;

public abstract class MachineBase : MonoBehaviour
{
    [Header("Temel Makine Bilgileri")]
    public Vector2Int gridPosition;
    public bool isOperational = true;
    public float powerConsumption = 1f;

    // Enerji durumu — EnergyConsumerComponent tarafından ayarlanır
    [HideInInspector] public bool hasPower = true;

    protected Dictionary<string, ItemStack> inventory = new Dictionary<string, ItemStack>();

    protected virtual void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegisterMachine(this);
        }
        else
        {
            Debug.LogWarning($"[{name}] GameManager bulunamadı, makine kayıt edilemedi.");
        }

        Initialize(gridPosition);
    }

    protected virtual void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.UnregisterMachine(this);
    }

    public virtual void Initialize(Vector2Int position)
    {
        gridPosition = position;
        isOperational = true;
    }

    public abstract void Tick();

    public virtual bool TryAddItem(ItemData item, int amount)
    {
        if (!isOperational || item == null || amount <= 0)
        {
            if (item == null) Debug.LogWarning($"[{name}] Null item eklenemez.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(item.itemId))
        {
            Debug.LogWarning($"[{name}] itemId boş, envantere eklenemedi.");
            return false;
        }

        if (!inventory.TryGetValue(item.itemId, out ItemStack stack) || stack == null)
        {
            inventory[item.itemId] = new ItemStack(item, amount);
            return true;
        }

        stack.Add(amount);
        return true;
    }

    public virtual bool TryRemoveItem(string itemId, int amount, out ItemData removedItem)
    {
        removedItem = null;

        if (!isOperational || string.IsNullOrWhiteSpace(itemId) || amount <= 0)
            return false;

        if (!inventory.TryGetValue(itemId, out ItemStack stack) || stack == null || stack.quantity < amount)
            return false;

        removedItem = stack.item;
        bool ok = stack.Remove(amount);
        if (ok && stack.IsEmpty)
            inventory.Remove(itemId);

        return ok;
    }

    public virtual bool TryRemoveAnyOne(out ItemData item, out int amount)
    {
        item = null;
        amount = 0;

        foreach (KeyValuePair<string, ItemStack> kv in inventory)
        {
            if (kv.Value == null || kv.Value.quantity <= 0 || kv.Value.item == null) continue;

            if (TryRemoveItem(kv.Key, 1, out ItemData removed))
            {
                item = removed;
                amount = 1;
                return true;
            }
        }

        return false;
    }

    public virtual int GetItemQuantity(string itemId)
    {
        if (string.IsNullOrWhiteSpace(itemId)) return 0;
        if (!inventory.TryGetValue(itemId, out ItemStack stack) || stack == null) return 0;
        return stack.quantity;
    }

    public virtual Dictionary<string, ItemStack> GetInventorySnapshot()
    {
        return new Dictionary<string, ItemStack>(inventory);
    }

    public virtual string GetStatus()
    {
        return $"{name} | Çalışma: {(isOperational ? "Aktif" : "Pasif")} | Güç: {powerConsumption:F1}";
    }
}
