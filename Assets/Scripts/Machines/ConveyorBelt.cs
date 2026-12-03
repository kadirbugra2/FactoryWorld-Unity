// FactoryWorld prototipi için makineler arasında eşya taşıyan konveyör bant sınıfı.
using UnityEngine;

public class ConveyorBelt : MachineBase
{
    [Header("Konveyör Ayarları")]
    public MachineBase inputMachine;
    public MachineBase outputMachine;
    [SerializeField] private float moveSpeed = 2f;

    private ItemStack currentItem;
    private GameObject visualItem;
    private float moveT;

    public override void Tick()
    {
        if (!isOperational) return;

        if (currentItem == null)
        {
            PullFromInput();
        }
        else
        {
            PushToOutput();
        }
    }

    private void Update()
    {
        if (currentItem == null || visualItem == null || inputMachine == null || outputMachine == null) return;

        moveT += Time.deltaTime * moveSpeed;
        Vector3 start = inputMachine.transform.position + Vector3.up * 1f;
        Vector3 end = outputMachine.transform.position + Vector3.up * 1f;
        visualItem.transform.position = Vector3.Lerp(start, end, Mathf.Clamp01(moveT));
    }

    private void PullFromInput()
    {
        if (inputMachine == null) return;

        bool pulled = inputMachine.TryRemoveAnyOne(out ItemData item, out int amount);
        if (!pulled || item == null || amount <= 0) return;

        currentItem = new ItemStack(item, amount);
        SpawnVisualItem(item);
        moveT = 0f;
        Debug.Log($"[Conveyor] {item.itemName} alındı.");
    }

    private void PushToOutput()
    {
        if (currentItem == null || outputMachine == null) return;

        if (!outputMachine.TryAddItem(currentItem.item, currentItem.quantity)) return;

        Debug.Log($"[Conveyor] {currentItem.item.itemName} hedef makineye aktarıldı.");
        currentItem = null;
        moveT = 0f;

        if (visualItem != null)
            Destroy(visualItem);
    }

    private void SpawnVisualItem(ItemData item)
    {
        if (visualItem != null) Destroy(visualItem);

        visualItem = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        visualItem.name = "ConveyorItemVisual";
        visualItem.transform.localScale = Vector3.one * 0.35f;

        Renderer r = visualItem.GetComponent<Renderer>();
        if (r != null)
        {
            Material m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            if (m == null) m = new Material(Shader.Find("Standard"));
            if (m != null)
            {
                m.color = item != null ? item.color : Color.white;
                r.material = m;
            }
        }

        Collider c = visualItem.GetComponent<Collider>();
        if (c != null) Destroy(c);

        if (inputMachine != null)
            visualItem.transform.position = inputMachine.transform.position + Vector3.up * 1f;
    }
}
