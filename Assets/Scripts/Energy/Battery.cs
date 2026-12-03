// FactoryWorld - Akü Depolama Birimi.
// Fazla enerjiyi depolar, açık olduğunda boşaltır.
// EnergyManager zaten global akü yönetir; bu sınıf ek kapasite ekler.
using UnityEngine;

public class Battery : MachineBase, IEnergyProducer, IEnergyConsumer
{
    [Header("Akü Ayarları")]
    [SerializeField] private float capacityMW     = 50f;  // Toplam kapasite
    [SerializeField] private float chargeRateMW   = 5f;   // Şarj hızı (tik başına)
    [SerializeField] private float dischargeRateMW = 5f;  // Deşarj hızı

    [Header("Durum")]
    [SerializeField] private float currentCharge;
    [SerializeField] private bool  isDischarging;  // true = enerji veriyor, false = şarj oluyor

    // IEnergyProducer — deşarj modunda enerji verir
    public bool  IsProducing => isDischarging && currentCharge > 0f;
    public float OutputMW    => isDischarging ? Mathf.Min(dischargeRateMW, currentCharge) : 0f;

    // IEnergyConsumer — şarj modunda enerji çeker
    public bool  NeedsPower  => !isDischarging && currentCharge < capacityMW;
    public float RequiredMW  => chargeRateMW;
    public int   Priority    => 1; // Düşük öncelik (makine kapatılmadan önce şarj durur)

    public float ChargePercent => capacityMW > 0 ? currentCharge / capacityMW : 0f;

    protected override void Start()
    {
        base.Start();
        if (EnergyManager.Instance != null)
        {
            EnergyManager.Instance.RegisterProducer(this);
            EnergyManager.Instance.RegisterConsumer(this);
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        if (EnergyManager.Instance != null)
        {
            EnergyManager.Instance.UnregisterProducer(this);
            EnergyManager.Instance.UnregisterConsumer(this);
        }
    }

    public void SetPowered(bool hasPower)
    {
        // EnergyManager güç verince şarj ol, vermeyince deşarj moduna geç
        isDischarging = !hasPower;
    }

    public override void Tick()
    {
        if (!isOperational) return;

        if (isDischarging)
        {
            // Deşarj
            float amount = Mathf.Min(dischargeRateMW, currentCharge);
            currentCharge -= amount;
            Debug.Log($"[Battery] Deşarj: -{amount:F1}MW Doluluk: {currentCharge:F1}/{capacityMW}");
        }
        else
        {
            // Şarj (EnergyManager SetPowered(true) çağırırsa)
            float amount = Mathf.Min(chargeRateMW, capacityMW - currentCharge);
            currentCharge += amount;
            Debug.Log($"[Battery] Şarj: +{amount:F1}MW Doluluk: {currentCharge:F1}/{capacityMW}");
        }
    }

    public override string GetStatus()
    {
        return $"Akü | {ChargePercent:P0} dolu | Mod: {(isDischarging ? "Deşarj" : "Şarj")}";
    }
}
