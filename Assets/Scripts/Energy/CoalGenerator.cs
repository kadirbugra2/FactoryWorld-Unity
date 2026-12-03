// FactoryWorld - Kömür Jeneratörü.
// Kömür tüketerek enerji üretir. IEnergyProducer arayüzünü uygular.
using UnityEngine;

public class CoalGenerator : MachineBase, IEnergyProducer
{
    [Header("Jeneratör Ayarları")]
    [Tooltip("Megawatt cinsinden güç çıktısı.")]
    [SerializeField] private float outputMW = 10f;

    [Tooltip("Her tikde tüketilen kömür miktarı.")]
    [SerializeField] private int coalPerTick = 1;

    [Tooltip("Kömür rezerv kapasitesi.")]
    [SerializeField] private int maxCoalStorage = 100;

    [Header("Durum")]
    [SerializeField] private int coalInStorage;
    [SerializeField] private bool isProducing;

    // IEnergyProducer
    public bool  IsProducing => isProducing;
    public float OutputMW    => outputMW;

    // Kömür deposunun dışarıdan okunabilir miktarı
    public int CoalInStorage => coalInStorage;
    public int MaxCoalStorage => maxCoalStorage;

    protected override void Start()
    {
        base.Start();
        // Enerji yöneticisine üretici olarak kayıt ol
        if (EnergyManager.Instance != null)
            EnergyManager.Instance.RegisterProducer(this);
        else
            Debug.LogWarning("[CoalGenerator] EnergyManager bulunamadı!");
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        if (EnergyManager.Instance != null)
            EnergyManager.Instance.UnregisterProducer(this);
    }

    public override void Tick()
    {
        if (!isOperational)
        {
            isProducing = false;
            return;
        }

        // Depoda kömür varsa yak ve enerji üret
        if (coalInStorage >= coalPerTick)
        {
            coalInStorage -= coalPerTick;
            isProducing = true;
            Debug.Log($"[CoalGenerator] {outputMW}MW üretildi. Kalan kömür: {coalInStorage}");
        }
        else
        {
            isProducing = false;
            Debug.LogWarning("[CoalGenerator] Kömür bitti! Enerji üretimi durdu.");
        }
    }

    /// <summary>
    /// Dışarıdan (konveyör/sandık) kömür eklenir.
    /// </summary>
    public bool AddCoal(int amount)
    {
        if (amount <= 0) return false;
        int space = maxCoalStorage - coalInStorage;
        if (space <= 0) return false;

        coalInStorage += Mathf.Min(amount, space);
        return true;
    }

    public override string GetStatus()
    {
        return $"Kömür Jeneratörü | {(isProducing ? $"{outputMW}MW Üretiyor" : "Durdu (Yakıt Yok)")} | Kömür: {coalInStorage}/{maxCoalStorage}";
    }
}
