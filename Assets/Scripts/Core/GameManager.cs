// FactoryWorld prototipi için oyun durumunu, tick döngüsünü ve global envanteri yöneten ana singleton sınıf.
using System;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Oyun Ayarları")]
    [SerializeField] private float tickInterval = 1f;

    [Header("İstatistikler")]
    [SerializeField] private int totalItemsProduced;
    [SerializeField] private float playtime;
    [SerializeField] private float researchPoints;

    private readonly List<MachineBase> machines = new List<MachineBase>();
    private readonly Dictionary<string, int> globalInventory = new Dictionary<string, int>();

    public IReadOnlyDictionary<string, int> GlobalInventory => globalInventory;
    public float ResearchPoints => researchPoints;
    public int TotalItemsProduced => totalItemsProduced;
    public float Playtime => playtime;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[GameManager] Birden fazla GameManager bulundu, yeni olan yok ediliyor.");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        InvokeRepeating(nameof(TickAllMachines), tickInterval, tickInterval);
        LoadGame();
        Debug.Log("[GameManager] Tick döngüsü başlatıldı.");
    }

    private void TickAllMachines()
    {
        // Önce enerji dengesi hesapla, sonra makineleri çalıştır
        if (EnergyManager.Instance != null)
            EnergyManager.Instance.EnergyTick();

        for (int i = 0; i < machines.Count; i++)
        {
            MachineBase machine = machines[i];
            if (machine == null) continue;
            try { machine.Tick(); }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"[GameManager] Makine Tick hatası ({machine.name}): {ex.Message}");
            }
        }
    }

    private void Update()
    {
        playtime += Time.deltaTime;
    }

    private void OnApplicationQuit()
    {
        SaveGame();
    }

    public void RegisterMachine(MachineBase machine)
    {
        if (machine == null) return;
        if (machines.Contains(machine)) return;
        machines.Add(machine);
        Debug.Log($"[GameManager] Makine kayıt edildi: {machine.name}");
    }

    public void UnregisterMachine(MachineBase machine)
    {
        if (machine == null) return;
        machines.Remove(machine);
    }

    private void TickAllMachines()
    {
        for (int i = 0; i < machines.Count; i++)
        {
            MachineBase machine = machines[i];
            if (machine == null) continue;

            try
            {
                machine.Tick();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[GameManager] Makine Tick hatası ({machine.name}): {ex.Message}");
            }
        }
    }

    public void AddToGlobalInventory(string itemId, int amount)
    {
        if (string.IsNullOrWhiteSpace(itemId) || amount == 0) return;

        if (!globalInventory.ContainsKey(itemId))
            globalInventory[itemId] = 0;

        globalInventory[itemId] += amount;
        if (globalInventory[itemId] < 0) globalInventory[itemId] = 0;
    }

    public int GetGlobalItemCount(string itemId)
    {
        if (string.IsNullOrWhiteSpace(itemId)) return 0;
        return globalInventory.TryGetValue(itemId, out int count) ? count : 0;
    }

    public void AddProducedItem(string itemId, int amount)
    {
        if (amount <= 0) return;
        totalItemsProduced += amount;
        AddToGlobalInventory(itemId, amount);
    }

    public void AddResearchPoints(float amount)
    {
        if (amount <= 0f) return;
        researchPoints += amount;
        Debug.Log($"[GameManager] Araştırma puanı güncellendi: {researchPoints:F1}");
    }

    [Serializable]
    private class SaveData
    {
        public float researchPoints;
        public int totalItemsProduced;
        public float playtime;
        public List<InventoryEntry> inventory = new List<InventoryEntry>();
    }

    [Serializable]
    private class InventoryEntry
    {
        public string itemId;
        public int amount;
    }

    public void SaveGame()
    {
        SaveData data = new SaveData
        {
            researchPoints = researchPoints,
            totalItemsProduced = totalItemsProduced,
            playtime = playtime
        };

        foreach (KeyValuePair<string, int> kv in globalInventory)
        {
            data.inventory.Add(new InventoryEntry { itemId = kv.Key, amount = kv.Value });
        }

        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString("FactoryWorld_Save", json);
        PlayerPrefs.Save();
        Debug.Log("[GameManager] Oyun kaydedildi.");
    }

    public void LoadGame()
    {
        if (!PlayerPrefs.HasKey("FactoryWorld_Save"))
        {
            Debug.Log("[GameManager] Kayıt bulunamadı, yeni oyun başlatılıyor.");
            return;
        }

        string json = PlayerPrefs.GetString("FactoryWorld_Save");
        if (string.IsNullOrWhiteSpace(json))
        {
            Debug.LogWarning("[GameManager] Kayıt verisi boş.");
            return;
        }

        SaveData data = JsonUtility.FromJson<SaveData>(json);
        if (data == null)
        {
            Debug.LogWarning("[GameManager] Kayıt verisi okunamadı.");
            return;
        }

        researchPoints = data.researchPoints;
        totalItemsProduced = data.totalItemsProduced;
        playtime = data.playtime;

        globalInventory.Clear();
        if (data.inventory != null)
        {
            for (int i = 0; i < data.inventory.Count; i++)
            {
                InventoryEntry entry = data.inventory[i];
                if (entry == null || string.IsNullOrWhiteSpace(entry.itemId)) continue;
                globalInventory[entry.itemId] = entry.amount;
            }
        }

        Debug.Log("[GameManager] Oyun kaydı yüklendi.");
    }
}
// Test yorumu Thu Dec  3 14:28:36 UTC 2026
