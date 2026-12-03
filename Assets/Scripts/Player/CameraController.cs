// FactoryWorld prototipi için 3. şahıs takip kamerası, döndürme, zoom ve çarpışma kontrol sınıfı.
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Takip Ayarları")]
    [SerializeField] private Transform target;
    [SerializeField] private float distance = 12f;
    [SerializeField] private float minDistance = 5f;
    [SerializeField] private float maxDistance = 30f;
    [SerializeField] private float heightOffset = 2.5f;
    [SerializeField] private float rotationSpeed = 140f;
    [SerializeField] private float smoothTime = 10f;
    [SerializeField] private LayerMask collisionMask = ~0;

    private float yaw;
    private float pitch = 20f;

    private void LateUpdate()
    {
        if (target == null) return;

        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 targetPos = target.position + Vector3.up * heightOffset;
        Vector3 desiredCameraPos = targetPos - (rot * Vector3.forward * distance);

        Vector3 finalPos = ResolveCollision(targetPos, desiredCameraPos);
        transform.position = Vector3.Lerp(transform.position, finalPos, Time.deltaTime * smoothTime);
        transform.LookAt(targetPos);
    }

    public void SetTarget(Transform followTarget)
    {
        target = followTarget;
    }

    public void Rotate(float mouseX, float mouseY)
    {
        yaw += mouseX * rotationSpeed * Time.deltaTime;
        pitch += mouseY * rotationSpeed * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, -15f, 75f);
    }

    public void Zoom(float scroll)
    {
        distance -= scroll * 10f;
        distance = Mathf.Clamp(distance, minDistance, maxDistance);
    }

    private Vector3 ResolveCollision(Vector3 origin, Vector3 desired)
    {
        Vector3 dir = (desired - origin).normalized;
        float dst = Vector3.Distance(origin, desired);

        if (Physics.SphereCast(origin, 0.35f, dir, out RaycastHit hit, dst, collisionMask, QueryTriggerInteraction.Ignore))
        {
            return hit.point - dir * 0.3f;
        }

        return desired;
    }
}
