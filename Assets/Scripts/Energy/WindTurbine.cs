// FactoryWorld - Rüzgar Türbini.
// Rastgele rüzgar hızına göre enerji üretir. Yakıt gerektirmez.
using UnityEngine;

public class WindTurbine : MachineBase, IEnergyProducer
{
    [Header("Türbin Ayarları")]
    [SerializeField] private float maxOutputMW = 7f;
    [SerializeField] private float minWindSpeed = 0.2f;  // Minimum üretim katsayısı
    [SerializeField] private float windChangeSpeed = 0.1f; // Rüzgar değişim hızı

    [Header("Durum")]
    [SerializeField] private float windFactor = 0.5f;   // 0–1 arası anlık rüzgar kuvveti
    [SerializeField] private float currentOutputMW;

    private float noiseOffset;

    // IEnergyProducer
    public bool  IsProducing => currentOutputMW > 0f;
    public float OutputMW    => currentOutputMW;

    protected override void Start()
    {
        base.Start();
        noiseOffset = Random.Range(0f, 1000f); // Her türbin farklı rüzgar alır
        if (EnergyManager.Instance != null)
            EnergyManager.Instance.RegisterProducer(this);
        else
            Debug.LogWarning("[WindTurbine] EnergyManager bulunamadı!");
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

        // Perlin gürültüsü ile yumuşak rüzgar simülasyonu
        windFactor = Mathf.Clamp01(
            Mathf.PerlinNoise(Time.time * windChangeSpeed + noiseOffset, 0f)
        );

        // Minimum rüzgar eşiğinin altındaysa türbin dönmez
        currentOutputMW = windFactor >= minWindSpeed
            ? maxOutputMW * windFactor
            : 0f;

        Debug.Log($"[WindTurbine] Rüzgar:{windFactor:P0} Çıktı:{currentOutputMW:F2}MW");
    }

    public override string GetStatus()
    {
        return $"Rüzgar Türbini | Rüzgar: {windFactor:P0} | Çıktı: {currentOutputMW:F2}/{maxOutputMW}MW";
    }
}
