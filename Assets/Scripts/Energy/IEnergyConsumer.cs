// FactoryWorld - Enerji tüketen tüm nesnelerin uyguladığı arayüz.
public interface IEnergyConsumer
{
    /// <summary>Bu tüketici şu an güce ihtiyaç duyuyor mu?</summary>
    bool NeedsPower { get; }

    /// <summary>Megawatt cinsinden gerekli güç.</summary>
    float RequiredMW { get; }

    /// <summary>Yük atma önceliği — yüksek olan önce güç alır.</summary>
    int Priority { get; }

    /// <summary>EnergyManager tarafından çağrılır; true = güç var, false = güç yok.</summary>
    void SetPowered(bool hasPower);
}
