// FactoryWorld - Enerji durumunu gösteren HUD bileşeni.
// Canvas'ın bir köşesine eklenir; EnergyManager'ı her 0.5 saniyede sorgular.
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnergyHUD : MonoBehaviour
{
    [Header("Metin Referansları")]
    [SerializeField] private TMP_Text productionText;   // "Üretim: X MW"
    [SerializeField] private TMP_Text consumptionText;  // "Tüketim: X MW"
    [SerializeField] private TMP_Text surplusText;      // "+X MW" veya "-X MW"
    [SerializeField] private TMP_Text batteryText;      // "Akü: X/Y MW"

    [Header("Görsel")]
    [SerializeField] private Image    batteryFillBar;   // Akü doluluk çubuğu
    [SerializeField] private Image    panelBackground;  // Arka plan rengi
    [SerializeField] private Color    surplusColor  = new Color(0.2f, 0.8f, 0.2f); // Yeşil
    [SerializeField] private Color    deficitColor  = new Color(0.9f, 0.2f, 0.2f); // Kırmızı
    [SerializeField] private Color    neutralColor  = Color.white;

    [Header("Ayarlar")]
    [SerializeField] private float refreshInterval = 0.5f;

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer < refreshInterval) return;
        timer = 0f;
        Refresh();
    }

    public void Refresh()
    {
        if (EnergyManager.Instance == null) return;

        float production  = EnergyManager.Instance.TotalProduction;
        float consumption = EnergyManager.Instance.TotalConsumption;
        float surplus     = EnergyManager.Instance.Surplus;
        float battery     = EnergyManager.Instance.BatteryCharge;
        float batteryMax  = EnergyManager.Instance.BatteryCapacity;

        if (productionText  != null) productionText.text  = $"⚡ Üretim: {production:F1} MW";
        if (consumptionText != null) consumptionText.text = $"🏭 Tüketim: {consumption:F1} MW";
        if (batteryText     != null) batteryText.text     = $"🔋 Akü: {battery:F1}/{batteryMax:F1} MW";

        // Artı/eksi dengesi
        if (surplusText != null)
        {
            if (surplus > 0.01f)
            {
                surplusText.text  = $"▲ +{surplus:F1} MW";
                surplusText.color = surplusColor;
            }
            else if (surplus < -0.01f)
            {
                surplusText.text  = $"▼ {surplus:F1} MW";
                surplusText.color = deficitColor;
            }
            else
            {
                surplusText.text  = "= 0.0 MW";
                surplusText.color = neutralColor;
            }
        }

        // Akü doluluk çubuğu
        if (batteryFillBar != null)
        {
            float fill = batteryMax > 0f ? battery / batteryMax : 0f;
            batteryFillBar.fillAmount = fill;
            batteryFillBar.color = Color.Lerp(deficitColor, surplusColor, fill);
        }

        // Panel arka planı: güç açığında kırmızı yanıp söner
        if (panelBackground != null)
        {
            if (surplus < -0.5f)
            {
                float alpha = Mathf.Abs(Mathf.Sin(Time.time * 3f)) * 0.3f + 0.1f;
                panelBackground.color = new Color(deficitColor.r, deficitColor.g, deficitColor.b, alpha);
            }
            else
            {
                panelBackground.color = new Color(0f, 0f, 0f, 0.4f);
            }
        }
    }
}
