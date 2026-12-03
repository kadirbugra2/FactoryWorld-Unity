// FactoryWorld - Elektrik Direği.
// Etrafındaki makinelerin enerji ağına bağlı sayılmasını sağlar.
// Birbirine yeterince yakın direkler otomatik bağlanır.
using System.Collections.Generic;
using UnityEngine;

public class PowerPole : MonoBehaviour
{
    [Header("Direk Ayarları")]
    [Tooltip("Bu direğin enerji ağını kapsadığı yarıçap (metre).")]
    [SerializeField] private float gridRadius = 15f;

    [Tooltip("Komşu direklerle bağlantı kurulabilecek maksimum mesafe.")]
    [SerializeField] private float connectionRadius = 20f;

    [Header("Görsel")]
    [SerializeField] private LineRenderer wireRenderer; // İsteğe bağlı tel çizimi
    [SerializeField] private Color activeColor   = Color.yellow;
    [SerializeField] private Color inactiveColor = Color.gray;

    public float GridRadius => gridRadius;

    private readonly List<PowerPole> connectedPoles = new List<PowerPole>();

    private void Start()
    {
        if (EnergyManager.Instance != null)
            EnergyManager.Instance.RegisterPowerPole(this);
        else
            Debug.LogWarning("[PowerPole] EnergyManager bulunamadı!");

        RefreshConnections();
    }

    private void OnDestroy()
    {
        if (EnergyManager.Instance != null)
            EnergyManager.Instance.UnregisterPowerPole(this);
    }

    /// <summary>
    /// Sahne içindeki tüm direkleri tarayarak yakın olanlarla bağlantı kurar.
    /// </summary>
    public void RefreshConnections()
    {
        connectedPoles.Clear();
        PowerPole[] allPoles = FindObjectsOfType<PowerPole>();
        foreach (PowerPole pole in allPoles)
        {
            if (pole == this) continue;
            float dist = Vector3.Distance(transform.position, pole.transform.position);
            if (dist <= connectionRadius)
                connectedPoles.Add(pole);
        }

        DrawWires();
        Debug.Log($"[PowerPole] {connectedPoles.Count} komşu direk bağlandı.");
    }

    // Bağlı direklere LineRenderer ile tel çizer
    private void DrawWires()
    {
        if (wireRenderer == null) return;

        int count = connectedPoles.Count;
        wireRenderer.positionCount = count > 0 ? count * 2 : 0;

        for (int i = 0; i < count; i++)
        {
            Vector3 from = transform.position + Vector3.up * 4f;
            Vector3 to   = connectedPoles[i].transform.position + Vector3.up * 4f;
            wireRenderer.SetPosition(i * 2,     from);
            wireRenderer.SetPosition(i * 2 + 1, to);
        }
    }

    // Editörde menzil görselleştirme
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 1f, 0f, 0.25f);
        Gizmos.DrawSphere(transform.position, gridRadius);
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.15f);
        Gizmos.DrawSphere(transform.position, connectionRadius);
    }
}
