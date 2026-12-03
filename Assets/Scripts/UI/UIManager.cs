// FactoryWorld prototipi için temel UI panellerini yöneten singleton sınıf.
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("UI Referansları")]
    [SerializeField] private BuildMenuUI buildMenuUI;
    [SerializeField] private ResourceHUD resourceHUD;
    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private GameObject machineDetailPanel;

    private bool isPauseOpen;
    private bool isInventoryOpen;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[UIManager] Birden fazla UIManager bulundu, yeni olan yok ediliyor.");
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            TogglePauseMenu();

        if (Input.GetKeyDown(KeyCode.Tab))
            ToggleInventory();
    }

    public void TogglePauseMenu()
    {
        isPauseOpen = !isPauseOpen;
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(isPauseOpen);

        Debug.Log($"[UIManager] Pause menü durumu: {(isPauseOpen ? "Açık" : "Kapalı")}");
    }

    public void ToggleInventory()
    {
        isInventoryOpen = !isInventoryOpen;
        if (inventoryPanel != null)
            inventoryPanel.SetActive(isInventoryOpen);

        Debug.Log($"[UIManager] Envanter paneli: {(isInventoryOpen ? "Açık" : "Kapalı")}");
    }

    public void ShowMachineDetails(MachineBase machine)
    {
        if (machine == null)
        {
            Debug.LogWarning("[UIManager] Makine detay paneli açılamadı, referans null.");
            return;
        }

        if (machineDetailPanel != null)
            machineDetailPanel.SetActive(true);

        Debug.Log($"[UIManager] Makine detayları açıldı: {machine.GetStatus()}");
    }

    public BuildMenuUI GetBuildMenuUI() => buildMenuUI;
    public ResourceHUD GetResourceHUD() => resourceHUD;
}
