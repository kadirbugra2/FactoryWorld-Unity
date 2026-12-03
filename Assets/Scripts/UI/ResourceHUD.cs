// FactoryWorld prototipi için üst sağdaki kaynak göstergesi HUD sınıfı.
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResourceHUD : MonoBehaviour
{
    [System.Serializable]
    public class ResourceDisplay
    {
        public string itemId;
        public string label;
        public Image icon;
        public TMP_Text valueText;
    }

    [SerializeField] private ResourceDisplay[] resources;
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
        if (GameManager.Instance == null || resources == null) return;

        for (int i = 0; i < resources.Length; i++)
        {
            ResourceDisplay display = resources[i];
            if (display == null || display.valueText == null) continue;

            if (display.itemId == "research_points")
            {
                display.valueText.text = Mathf.FloorToInt(GameManager.Instance.ResearchPoints).ToString();
            }
            else
            {
                int count = GameManager.Instance.GetGlobalItemCount(display.itemId);
                display.valueText.text = count.ToString();
            }
        }
    }
}
