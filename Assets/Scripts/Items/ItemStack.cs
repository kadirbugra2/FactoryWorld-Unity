// FactoryWorld prototipi için envanterde tutulan eşya miktarı veri sınıfı.
[System.Serializable]
public class ItemStack
{
    public ItemData item;
    public int quantity;

    public ItemStack(ItemData item, int quantity)
    {
        this.item = item;
        this.quantity = quantity;
    }

    public bool IsEmpty => quantity <= 0;
    public void Add(int amount) => quantity += amount;

    public bool Remove(int amount)
    {
        if (quantity < amount) return false;
        quantity -= amount;
        return true;
    }
}
