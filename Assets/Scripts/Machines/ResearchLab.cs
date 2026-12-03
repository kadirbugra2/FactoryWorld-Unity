// FactoryWorld prototipi için science pack tüketip araştırma puanı üreten laboratuvar sınıfı.
using UnityEngine;

public class ResearchLab : MachineBase
{
    [Header("Araştırma Ayarları")]
    [SerializeField] private ItemData sciencePackItem;
    [SerializeField] private float researchPointsPerSecond = 1f;

    public int sciencePacksConsumed;

    public override void Tick()
    {
        if (!isOperational || sciencePackItem == null || researchPointsPerSecond <= 0f) return;

        bool consumed = TryRemoveItem(sciencePackItem.itemId, 1, out _);
        if (!consumed) return;

        sciencePacksConsumed++;
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddResearchPoints(researchPointsPerSecond);
            Debug.Log($"[ResearchLab] Araştırma puanı üretildi: +{researchPointsPerSecond}");
        }
        else
        {
            Debug.LogWarning("[ResearchLab] GameManager bulunamadı, araştırma puanı eklenemedi.");
        }
    }
}
