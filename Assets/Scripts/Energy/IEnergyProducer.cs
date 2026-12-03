// FactoryWorld - Enerji üreten tüm nesnelerin uyguladığı arayüz.
public interface IEnergyProducer
{
    /// <summary>Bu tik enerji üretiyor mu?</summary>
    bool IsProducing { get; }

    /// <summary>Megawatt cinsinden anlık çıktı.</summary>
    float OutputMW { get; }
}
