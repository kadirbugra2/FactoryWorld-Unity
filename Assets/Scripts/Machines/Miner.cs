// FactoryWorld prototipi için ham kaynak üreten madenci makinesi.
using System.Collections.Generic;
using UnityEngine;

public class Miner : MachineBase
{
    [Header("Madenci Ayarları")]
    [SerializeField] private float mineRate = 1f;
    [SerializeField] private ItemData targetResource;
    [SerializeField] private int outputSlotCount = 3;
    [SerializeField] private int outputStackLimit = 100;
    [SerializeField] private List<MachineBase> outputTargets = new List<MachineBase>();

    private float productionTimer;
    private Vector3 initialScale;

    protected override void Start()
    {
        base.Start();
        initialScale = transform.localScale;
    }

    private void Update()
    {
        float bob = 1f + Mathf.Sin(Time.time * 4f) * 0.03f;
        transform.localScale = initialScale * bob;
    }

    public override void Tick()
    {
        if (!isOperational || targetResource == null || mineRate <= 0f)
            return;

        productionTimer += 1f;
        float cycle = 1f / mineRate;

        while (productionTimer >= cycle)
        {
            productionTimer -= cycle;

            if (!HasOutputSpace())
            {
                Debug.Log("[Miner] Çıkış envanteri dolu, üretim bekliyor.");
                break;
            }

            bool added = TryAddItemWithLimit(targetResource, 1);
            if (added)
            {
                GameManager.Instance?.AddProducedItem(targetResource.itemId, 1);
                TryPushOutputs();
            }
        }
    }

    private bool TryAddItemWithLimit(ItemData item, int amount)
    {
        if (item == null || amount <= 0) return false;

        if (!inventory.TryGetValue(item.itemId, out ItemStack stack) || stack == null)
        {
            if (inventory.Count >= outputSlotCount) return false;
            inventory[item.itemId] = new ItemStack(item, amount);
            return true;
        }

        if (stack.quantity + amount > outputStackLimit) return false;
        stack.Add(amount);
        return true;
    }

    private bool HasOutputSpace()
    {
        if (targetResource == null) return false;

        if (inventory.TryGetValue(targetResource.itemId, out ItemStack stack) && stack != null)
            return stack.quantity < outputStackLimit;

        return inventory.Count < outputSlotCount;
    }

    private void TryPushOutputs()
    {
        if (outputTargets == null || outputTargets.Count == 0) return;

        foreach (MachineBase target in outputTargets)
        {
            if (target == null) continue;
            if (!TryRemoveItem(targetResource.itemId, 1, out ItemData removed)) continue;

            bool moved = target.TryAddItem(removed, 1);
            if (!moved)
                TryAddItem(removed, 1);
        }
    }
}
