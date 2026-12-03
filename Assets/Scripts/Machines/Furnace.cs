// FactoryWorld prototipi için ham maddeyi işlenmiş ürüne dönüştüren fırın makinesi.
using System.Collections.Generic;
using UnityEngine;

public class Furnace : MachineBase
{
    [System.Serializable]
    public class FurnaceRecipe
    {
        public ItemData inputItem;
        public int inputAmount = 1;
        public ItemData outputItem;
        public int outputAmount = 1;
        public float processTime = 2f;
    }

    [Header("Fırın Ayarları")]
    [SerializeField] private int inputSlotCount = 2;
    [SerializeField] private int outputSlotCount = 2;
    [SerializeField] private int maxStackSize = 100;
    [SerializeField] private List<FurnaceRecipe> recipes = new List<FurnaceRecipe>();

    private Dictionary<string, ItemStack> inputInventory = new Dictionary<string, ItemStack>();
    private Dictionary<string, ItemStack> outputInventory = new Dictionary<string, ItemStack>();
    private FurnaceRecipe activeRecipe;
    private float processTimer;

    public float Progress => activeRecipe == null || activeRecipe.processTime <= 0f ? 0f : Mathf.Clamp01(processTimer / activeRecipe.processTime);

    public override void Tick()
    {
        if (!isOperational) return;

        if (activeRecipe == null)
        {
            activeRecipe = FindValidRecipe();
            if (activeRecipe != null)
            {
                ConsumeInput(activeRecipe);
                processTimer = 0f;
                Debug.Log($"[Furnace] İşlem başladı: {activeRecipe.inputItem?.itemName} -> {activeRecipe.outputItem?.itemName}");
            }
            return;
        }

        processTimer += 1f;
        if (processTimer < activeRecipe.processTime) return;

        bool outputAdded = AddToInventory(outputInventory, outputSlotCount, activeRecipe.outputItem, activeRecipe.outputAmount);
        if (outputAdded)
        {
            GameManager.Instance?.AddProducedItem(activeRecipe.outputItem.itemId, activeRecipe.outputAmount);
            Debug.Log($"[Furnace] Üretim tamamlandı: {activeRecipe.outputItem.itemName} x{activeRecipe.outputAmount}");
            activeRecipe = null;
            processTimer = 0f;
        }
        else
        {
            Debug.Log("[Furnace] Çıkış dolu, ürün teslim edilemedi.");
            processTimer = activeRecipe.processTime;
        }
    }

    public override bool TryAddItem(ItemData item, int amount)
    {
        if (item == null || amount <= 0) return false;
        return AddToInventory(inputInventory, inputSlotCount, item, amount);
    }

    public override bool TryRemoveItem(string itemId, int amount, out ItemData removedItem)
    {
        removedItem = null;
        if (TryRemoveFromInventory(outputInventory, itemId, amount, out removedItem)) return true;
        return TryRemoveFromInventory(inputInventory, itemId, amount, out removedItem);
    }

    public override Dictionary<string, ItemStack> GetInventorySnapshot()
    {
        Dictionary<string, ItemStack> combined = new Dictionary<string, ItemStack>();
        MergeInto(combined, inputInventory);
        MergeInto(combined, outputInventory);
        return combined;
    }

    private FurnaceRecipe FindValidRecipe()
    {
        foreach (FurnaceRecipe recipe in recipes)
        {
            if (recipe == null || recipe.inputItem == null || recipe.outputItem == null) continue;
            if (!inputInventory.TryGetValue(recipe.inputItem.itemId, out ItemStack stack) || stack == null) continue;
            if (stack.quantity < recipe.inputAmount) continue;

            if (CanAddToOutput(recipe.outputItem, recipe.outputAmount))
                return recipe;
        }
        return null;
    }

    private void ConsumeInput(FurnaceRecipe recipe)
    {
        if (recipe?.inputItem == null) return;
        TryRemoveFromInventory(inputInventory, recipe.inputItem.itemId, recipe.inputAmount, out _);
    }

    private bool CanAddToOutput(ItemData item, int amount)
    {
        if (item == null) return false;
        if (!outputInventory.TryGetValue(item.itemId, out ItemStack stack) || stack == null)
            return outputInventory.Count < outputSlotCount;

        return stack.quantity + amount <= maxStackSize;
    }

    private bool AddToInventory(Dictionary<string, ItemStack> dict, int slotLimit, ItemData item, int amount)
    {
        if (item == null || amount <= 0) return false;

        if (!dict.TryGetValue(item.itemId, out ItemStack stack) || stack == null)
        {
            if (dict.Count >= slotLimit) return false;
            dict[item.itemId] = new ItemStack(item, amount);
            return true;
        }

        if (stack.quantity + amount > maxStackSize) return false;
        stack.Add(amount);
        return true;
    }

    private bool TryRemoveFromInventory(Dictionary<string, ItemStack> dict, string itemId, int amount, out ItemData removed)
    {
        removed = null;
        if (string.IsNullOrWhiteSpace(itemId) || amount <= 0) return false;
        if (!dict.TryGetValue(itemId, out ItemStack stack) || stack == null || stack.quantity < amount) return false;

        removed = stack.item;
        stack.Remove(amount);
        if (stack.IsEmpty) dict.Remove(itemId);
        return true;
    }

    private void MergeInto(Dictionary<string, ItemStack> target, Dictionary<string, ItemStack> source)
    {
        foreach (KeyValuePair<string, ItemStack> kv in source)
        {
            if (kv.Value == null || kv.Value.item == null) continue;

            if (!target.TryGetValue(kv.Key, out ItemStack stack) || stack == null)
                target[kv.Key] = new ItemStack(kv.Value.item, kv.Value.quantity);
            else
                stack.Add(kv.Value.quantity);
        }
    }
}
