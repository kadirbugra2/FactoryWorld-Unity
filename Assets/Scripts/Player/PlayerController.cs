// FactoryWorld prototipi için karakter hareketi, etkileşim ve kamera girdilerini yöneten oyuncu kontrol sınıfı.
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float interactionRange = 4f;

    [Header("Referanslar")]
    [SerializeField] private CameraController cameraController;

    private CharacterController characterController;
    private Vector3 velocity;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        if (characterController == null)
            Debug.LogWarning("[PlayerController] CharacterController bulunamadı.");
    }

    private void Update()
    {
        if (characterController == null) return;

        HandleMovement();
        HandleInteraction();
        HandleCameraInput();
    }

    private void HandleMovement()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 forward = transform.forward;
        Vector3 right = transform.right;
        Vector3 move = (forward * v + right * h).normalized;

        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? moveSpeed * 2f : moveSpeed;
        characterController.Move(move * currentSpeed * Time.deltaTime);

        if (characterController.isGrounded && velocity.y < 0f)
            velocity.y = -2f;

        velocity.y += gravity * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);
    }

    private void HandleInteraction()
    {
        if (!Input.GetKeyDown(KeyCode.E)) return;

        Collider[] hits = Physics.OverlapSphere(transform.position, interactionRange);
        MachineBase nearest = null;
        float nearestDistance = float.MaxValue;

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i] == null) continue;
            MachineBase machine = hits[i].GetComponentInParent<MachineBase>();
            if (machine == null) continue;

            float d = Vector3.Distance(transform.position, machine.transform.position);
            if (d < nearestDistance)
            {
                nearestDistance = d;
                nearest = machine;
            }
        }

        if (nearest != null)
        {
            Debug.Log($"[PlayerController] Makine ile etkileşim: {nearest.name}");
            UIManager.Instance?.ShowMachineDetails(nearest);
        }
        else
        {
            Debug.Log("[PlayerController] Yakında etkileşime açık makine yok.");
        }
    }

    private void HandleCameraInput()
    {
        if (cameraController == null) return;

        if (Input.GetMouseButton(1))
        {
            cameraController.Rotate(Input.GetAxis("Mouse X"), -Input.GetAxis("Mouse Y"));
        }

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.001f)
        {
            cameraController.Zoom(scroll);
        }
    }
}
