// FactoryWorld prototipi için bina seçimi yapan sol panel yapı menüsü sınıfı.
using UnityEngine;
using UnityEngine.UI;

public class BuildMenuUI : MonoBehaviour
{
    [System.Serializable]
    public class BuildingButtonBinding
    {
        public string displayName;
        public Button button;
        public BuildingData buildingData;
        [TextArea] public string costTooltip;
    }

    [SerializeField] private BuildingButtonBinding[] buildingButtons;

    private void Start()
    {
        if (buildingButtons == null) return;

        for (int i = 0; i < buildingButtons.Length; i++)
        {
            int index = i;
            BuildingButtonBinding binding = buildingButtons[i];
            if (binding == null || binding.button == null) continue;

            binding.button.onClick.AddListener(() => OnBuildingButtonClicked(index));
        }
    }

    private void OnBuildingButtonClicked(int index)
    {
        if (buildingButtons == null || index < 0 || index >= buildingButtons.Length) return;

        BuildingButtonBinding binding = buildingButtons[index];
        if (binding == null)
        {
            Debug.LogWarning("[BuildMenuUI] Geçersiz buton bağlaması.");
            return;
        }

        if (binding.buildingData == null)
        {
            Debug.LogWarning($"[BuildMenuUI] {binding.displayName} için BuildingData atanmamış.");
            return;
        }

        BuildManager.Instance?.StartBuildMode(binding.buildingData);

        string tooltip = string.IsNullOrWhiteSpace(binding.costTooltip)
            ? BuildCostText(binding.buildingData)
            : binding.costTooltip;

        Debug.Log($"[BuildMenuUI] Seçildi: {binding.displayName} | Maliyet: {tooltip}");
    }

    private string BuildCostText(BuildingData data)
    {
        if (data == null || data.costs == null || data.costs.Count == 0)
            return "Ücretsiz";

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        for (int i = 0; i < data.costs.Count; i++)
        {
            BuildingCost c = data.costs[i];
            if (c == null || c.item == null) continue;
            if (sb.Length > 0) sb.Append(", ");
            sb.Append(c.item.itemName).Append(" x").Append(c.amount);
        }

        return sb.Length > 0 ? sb.ToString() : "Ücretsiz";
    }
}
