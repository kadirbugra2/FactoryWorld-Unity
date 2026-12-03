// FactoryWorld - Güneş Paneli.
// Yakıt gerektirmeden gündüz enerji üretir. Gece üretim sıfırlanır.
using UnityEngine;

public class SolarPanel : MachineBase, IEnergyProducer
{
    [Header("Güneş Paneli Ayarları")]
    [SerializeField] private float peakOutputMW = 5f;   // Öğlen maksimum üretim
    [SerializeField] private bool  useTimeOfDay = true; // Gece/gündüz döngüsü etkin mi?

    [Header("Durum")]
    [SerializeField] private float currentOutputMW;

    // IEnergyProducer
    public bool  IsProducing => currentOutputMW > 0f;
    public float OutputMW    => currentOutputMW;

    protected override void Start()
    {
        base.Start();
        if (EnergyManager.Instance != null)
            EnergyManager.Instance.RegisterProducer(this);
        else
            Debug.LogWarning("[SolarPanel] EnergyManager bulunamadı!");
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
            currentOutputMW = 0f;
            return;
        }

        if (useTimeOfDay)
        {
            // Unity'nin saat sistemini (0-24) kullanarak sinüs eğrisi çiz
            // 0=gece, 0.5=öğlen — prototipte Time.time ile simüle edilir
            float hour = (Time.time / 60f) % 24f; // Her gerçek dakika = 1 oyun saati
            if (hour >= 6f && hour <= 18f)
            {
                float t = Mathf.Sin(Mathf.PI * (hour - 6f) / 12f); // 0→1→0
                currentOutputMW = peakOutputMW * t;
            }
            else
            {
                currentOutputMW = 0f; // Gece
            }
        }
        else
        {
            // Basit mod: Sabit tam güç
            currentOutputMW = peakOutputMW;
        }

        Debug.Log($"[SolarPanel] Çıktı: {currentOutputMW:F2}MW");
    }

    public override string GetStatus()
    {
        return $"Güneş Paneli | Çıktı: {currentOutputMW:F2}/{peakOutputMW}MW";
    }
}
