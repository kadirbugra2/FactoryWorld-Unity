// FactoryWorld prototipi için item veritabanı ve hızlı erişim yöneticisi.
using System.Collections.Generic;
using UnityEngine;

public class ItemDatabase : MonoBehaviour
{
    public static ItemDatabase Instance { get; private set; }

    [SerializeField] private List<ItemData> items = new List<ItemData>();
    private Dictionary<string, ItemData> itemLookup = new Dictionary<string, ItemData>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[ItemDatabase] Birden fazla ItemDatabase bulundu, yeni olan yok ediliyor.");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        BuildLookup();
    }

    public void BuildLookup()
    {
        itemLookup.Clear();

        for (int i = 0; i < items.Count; i++)
        {
            ItemData data = items[i];
            if (data == null || string.IsNullOrWhiteSpace(data.itemId))
            {
                Debug.LogWarning($"[ItemDatabase] Geçersiz item bulundu. Index: {i}");
                continue;
            }

            if (itemLookup.ContainsKey(data.itemId))
            {
                Debug.LogWarning($"[ItemDatabase] Aynı itemId tekrar ediyor: {data.itemId}");
                continue;
            }

            itemLookup.Add(data.itemId, data);
        }

        Debug.Log($"[ItemDatabase] {itemLookup.Count} item lookup tablosuna eklendi.");
    }

    public ItemData GetItem(string itemId)
    {
        if (string.IsNullOrWhiteSpace(itemId)) return null;
        itemLookup.TryGetValue(itemId, out ItemData item);
        return item;
    }

    public List<ItemData> GetAllItems()
    {
        return items;
    }
}
