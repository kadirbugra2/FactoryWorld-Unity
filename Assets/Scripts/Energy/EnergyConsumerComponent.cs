// FactoryWorld - Herhangi bir MachineBase'e eklenebilen enerji tüketici bileşeni.
// Bu component ile makine EnergyManager'ın yük atma sistemine dahil edilir.
using UnityEngine;

[RequireComponent(typeof(MachineBase))]
public class EnergyConsumerComponent : MonoBehaviour, IEnergyConsumer
{
    [Header("Tüketim Ayarları")]
    [SerializeField] private float requiredMW = 2f;
    [SerializeField] private int   priority   = 5; // 1=düşük, 10=kritik

    [Header("Durum")]
    [SerializeField] private bool hasPower = true;

    private MachineBase machine;

    // IEnergyConsumer
    public bool  NeedsPower => machine != null && machine.isOperational;
    public float RequiredMW => requiredMW;
    public int   Priority   => priority;

    /// <summary>Makinenin güç durumu. EnergyManager tarafından ayarlanır.</summary>
    public bool HasPower => hasPower;

    private void Awake()
    {
        machine = GetComponent<MachineBase>();
    }

    private void Start()
    {
        if (EnergyManager.Instance != null)
            EnergyManager.Instance.RegisterConsumer(this);
        else
            Debug.LogWarning($"[EnergyConsumerComponent] {name}: EnergyManager bulunamadı!");
    }

    private void OnDestroy()
    {
        if (EnergyManager.Instance != null)
            EnergyManager.Instance.UnregisterConsumer(this);
    }

    public void SetPowered(bool powered)
    {
        hasPower = powered;

        // Makine bileşenini güç durumuna göre aktif/pasif yap
        if (machine != null)
            machine.isOperational = powered;

        Debug.Log($"[EnergyConsumerComponent] {name}: Güç {(powered ? "VAR" : "YOK")}");
    }
}
