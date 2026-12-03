// FactoryWorld prototipi için inşa modu, hologram ve yerleştirme akışını yöneten sınıf.
using UnityEngine;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance { get; private set; }

    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask placementMask = ~0;

    private BuildingData selectedBuilding;
    private bool buildMode;
    private GameObject hologram;
    private Quaternion currentRotation = Quaternion.identity;
    private Vector2Int lastGridPos = new Vector2Int(-999, -999);

    public bool IsBuildMode => buildMode;
    public BuildingData SelectedBuilding => selectedBuilding;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[BuildManager] Birden fazla BuildManager bulundu, yeni olan yok ediliyor.");
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Update()
    {
        if (!buildMode || selectedBuilding == null || GridSystem.Instance == null) return;

        UpdateHologram();

        if (Input.GetKeyDown(KeyCode.R))
        {
            currentRotation *= Quaternion.Euler(0f, 90f, 0f);
            if (hologram != null) hologram.transform.rotation = currentRotation;
            Debug.Log("[BuildManager] Bina döndürüldü.");
        }

        if (Input.GetMouseButtonDown(1))
        {
            CancelBuildMode();
        }

        if (Input.GetMouseButtonDown(0))
        {
            TryPlaceSelectedBuilding();
        }
    }

    public void StartBuildMode(BuildingData data)
    {
        if (data == null)
        {
            Debug.LogWarning("[BuildManager] Build modu başlatılamadı, BuildingData null.");
            return;
        }

        selectedBuilding = data;
        buildMode = true;
        currentRotation = Quaternion.identity;
        CreateOrUpdateHologram();
        Debug.Log($"[BuildManager] İnşa modu aktif: {data.buildingName}");
    }

    public void CancelBuildMode()
    {
        buildMode = false;
        selectedBuilding = null;
        lastGridPos = new Vector2Int(-999, -999);

        if (hologram != null)
        {
            Destroy(hologram);
            hologram = null;
        }

        Debug.Log("[BuildManager] İnşa modu iptal edildi.");
    }

    private void CreateOrUpdateHologram()
    {
        if (hologram != null) Destroy(hologram);

        if (selectedBuilding != null && selectedBuilding.prefab != null)
        {
            hologram = Instantiate(selectedBuilding.prefab);
        }
        else
        {
            hologram = GameObject.CreatePrimitive(PrimitiveType.Cube);
            DestroyIfColliderExists(hologram);
            hologram.transform.localScale = new Vector3(selectedBuilding.gridSize.x * 2f, 2f, selectedBuilding.gridSize.y * 2f);
        }

        SetHologramMaterial(Color.blue);
    }

    private void UpdateHologram()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        if (mainCamera == null || hologram == null) return;

        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        Plane ground = new Plane(Vector3.up, Vector3.zero);

        if (!ground.Raycast(ray, out float enter)) return;

        Vector3 hitPoint = ray.GetPoint(enter);
        Vector2Int gridPos = GridSystem.Instance.WorldToGrid(hitPoint);

        if (gridPos != lastGridPos)
        {
            lastGridPos = gridPos;
            Vector3 worldPos = GridSystem.Instance.GridToWorld(gridPos);
            hologram.transform.position = worldPos;
            hologram.transform.rotation = currentRotation;

            bool canPlace = GridSystem.Instance.CanPlace(gridPos, selectedBuilding.gridSize);
            SetHologramMaterial(canPlace ? Color.blue : Color.red);
        }
    }

    private void TryPlaceSelectedBuilding()
    {
        if (selectedBuilding == null || GridSystem.Instance == null || mainCamera == null)
        {
            Debug.LogWarning("[BuildManager] Yerleştirme başarısız: Eksik referans.");
            return;
        }

        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        Plane ground = new Plane(Vector3.up, Vector3.zero);

        if (!ground.Raycast(ray, out float enter)) return;

        Vector2Int gridPos = GridSystem.Instance.WorldToGrid(ray.GetPoint(enter));
        if (!GridSystem.Instance.CanPlace(gridPos, selectedBuilding.gridSize))
        {
            Debug.Log("[BuildManager] Bu hücreye yerleştirme yapılamıyor.");
            return;
        }

        GameObject instance = null;
        if (selectedBuilding.prefab != null)
        {
            instance = Instantiate(selectedBuilding.prefab, GridSystem.Instance.GridToWorld(gridPos), currentRotation);
        }
        else
        {
            instance = GameObject.CreatePrimitive(PrimitiveType.Cube);
            instance.transform.position = GridSystem.Instance.GridToWorld(gridPos);
            instance.transform.rotation = currentRotation;
            instance.transform.localScale = new Vector3(selectedBuilding.gridSize.x * 2f, 2f, selectedBuilding.gridSize.y * 2f);
        }

        if (instance == null)
        {
            Debug.LogWarning("[BuildManager] Bina instantiate edilemedi.");
            return;
        }

        MachineBase machine = instance.GetComponent<MachineBase>();
        if (machine == null)
        {
            machine = instance.AddComponent<StorageChest>();
            Debug.LogWarning("[BuildManager] Prefab'de MachineBase yoktu, geçici StorageChest eklendi.");
        }

        machine.Initialize(gridPos);
        bool placed = GridSystem.Instance.PlaceMachine(gridPos, selectedBuilding.gridSize, machine);
        if (!placed)
        {
            Destroy(instance);
            Debug.LogWarning("[BuildManager] Grid kilidi alınamadı, yerleştirme geri alındı.");
            return;
        }

        Debug.Log($"[BuildManager] {selectedBuilding.buildingName} yerleştirildi. Grid: {gridPos}");
    }

    private void SetHologramMaterial(Color color)
    {
        if (hologram == null) return;

        Renderer[] renderers = hologram.GetComponentsInChildren<Renderer>();
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null) continue;
            Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            if (mat == null) mat = new Material(Shader.Find("Standard"));
            if (mat == null) continue;

            Color c = color;
            c.a = 0.4f;
            mat.color = c;
            renderers[i].material = mat;
        }
    }

    private void DestroyIfColliderExists(GameObject target)
    {
        if (target == null) return;
        Collider col = target.GetComponent<Collider>();
        if (col != null) Destroy(col);
    }
}
