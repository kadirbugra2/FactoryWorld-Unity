// FactoryWorld - Enerji ağını yöneten merkezi singleton.
// Tüm üreticileri ve tüketicileri takip eder, güç dengesi hesaplar.
using System.Collections.Generic;
using UnityEngine;

public class EnergyManager : MonoBehaviour
{
    public static EnergyManager Instance { get; private set; }

    [Header("Enerji Ağı Durumu")]
    [SerializeField] private float totalProduction;   // MW cinsinden toplam üretim
    [SerializeField] private float totalConsumption;  // MW cinsinden toplam tüketim
    [SerializeField] private float batteryCharge;     // Mevcut akü dolumu
    [SerializeField] private float batteryCapacity = 100f; // Maksimum akü kapasitesi

    // Tüm kayıtlı enerji üreticileri
    private readonly List<IEnergyProducer> producers = new List<IEnergyProducer>();
    // Tüm kayıtlı enerji tüketicileri
    private readonly List<IEnergyConsumer> consumers = new List<IEnergyConsumer>();
    // Enerji direği sınır bölgeleri (makine pozisyonunun direk menzilinde olup olmadığı)
    private readonly List<PowerPole> powerPoles = new List<PowerPole>();

    // Dışarıdan okunabilir özellikler
    public float TotalProduction  => totalProduction;
    public float TotalConsumption => totalConsumption;
    public float BatteryCharge    => batteryCharge;
    public float BatteryCapacity  => batteryCapacity;
    public float Surplus          => totalProduction - totalConsumption;
    public bool  HasPower         => totalProduction + batteryCharge > 0f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Debug.Log("[EnergyManager] Enerji sistemi başlatıldı.");
    }

    // ----------------------------------------------------------------
    // Kayıt / Silme
    // ----------------------------------------------------------------
    public void RegisterProducer(IEnergyProducer producer)
    {
        if (producer != null && !producers.Contains(producer))
            producers.Add(producer);
    }

    public void UnregisterProducer(IEnergyProducer producer)
    {
        producers.Remove(producer);
    }

    public void RegisterConsumer(IEnergyConsumer consumer)
    {
        if (consumer != null && !consumers.Contains(consumer))
            consumers.Add(consumer);
    }

    public void UnregisterConsumer(IEnergyConsumer consumer)
    {
        consumers.Remove(consumer);
    }

    public void RegisterPowerPole(PowerPole pole)
    {
        if (pole != null && !powerPoles.Contains(pole))
            powerPoles.Add(pole);
    }

    public void UnregisterPowerPole(PowerPole pole)
    {
        powerPoles.Remove(pole);
    }

    // ----------------------------------------------------------------
    // Her saniye GameManager tarafından çağrılır
    // ----------------------------------------------------------------
    public void EnergyTick()
    {
        // 1) Toplam üretimi hesapla
        totalProduction = 0f;
        for (int i = 0; i < producers.Count; i++)
        {
            IEnergyProducer p = producers[i];
            if (p != null && p.IsProducing)
                totalProduction += p.OutputMW;
        }

        // 2) Toplam tüketimi hesapla
        totalConsumption = 0f;
        for (int i = 0; i < consumers.Count; i++)
        {
            IEnergyConsumer c = consumers[i];
            if (c != null && c.NeedsPower)
                totalConsumption += c.RequiredMW;
        }

        // 3) Denge
        float balance = totalProduction - totalConsumption;

        if (balance >= 0f)
        {
            // Fazla enerji aküyü şarj eder
            batteryCharge = Mathf.Min(batteryCapacity, batteryCharge + balance);
            // Tüm tüketiciler tam güç alır
            SetAllConsumersPowered(true);
        }
        else
        {
            // Açık, önce aküden karşıla
            float deficit = -balance;
            if (batteryCharge >= deficit)
            {
                batteryCharge -= deficit;
                SetAllConsumersPowered(true);
            }
            else
            {
                // Akü de yetersiz — tüketicileri güç önceliğine göre kapat
                batteryCharge = 0f;
                ApplyLoadShedding(totalProduction);
            }
        }

        Debug.Log($"[EnergyManager] Üretim:{totalProduction:F1}MW Tüketim:{totalConsumption:F1}MW " +
                  $"Akü:{batteryCharge:F1}/{batteryCapacity:F1}MW");
    }

    // Tüm tüketicilerin güç durumunu aynı anda ayarla
    private void SetAllConsumersPowered(bool powered)
    {
        for (int i = 0; i < consumers.Count; i++)
        {
            if (consumers[i] != null)
                consumers[i].SetPowered(powered);
        }
    }

    // Yük atma: Önce düşük öncelikli makineler kapatılır
    private void ApplyLoadShedding(float availableMW)
    {
        // Tüketicileri önceliğe göre sırala (büyük öncelik önce)
        consumers.Sort((a, b) =>
        {
            int pa = a?.Priority ?? 0;
            int pb = b?.Priority ?? 0;
            return pb.CompareTo(pa);
        });

        float remaining = availableMW;
        for (int i = 0; i < consumers.Count; i++)
        {
            IEnergyConsumer c = consumers[i];
            if (c == null) continue;

            if (remaining >= c.RequiredMW)
            {
                c.SetPowered(true);
                remaining -= c.RequiredMW;
            }
            else
            {
                c.SetPowered(false);
            }
        }
    }

    // Belirli bir dünya pozisyonunun herhangi bir elektrik direğinin
    // menzilinde olup olmadığını döndürür.
    public bool IsInPowerGrid(Vector3 worldPosition)
    {
        for (int i = 0; i < powerPoles.Count; i++)
        {
            PowerPole pole = powerPoles[i];
            if (pole == null) continue;
            float dist = Vector3.Distance(worldPosition, pole.transform.position);
            if (dist <= pole.GridRadius)
                return true;
        }
        return false;
    }
}
