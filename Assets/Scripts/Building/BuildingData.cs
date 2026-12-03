// FactoryWorld prototipi için bina tanımı, prefab ve maliyet verilerini tutan ScriptableObject.
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewBuilding", menuName = "FactoryWorld/Building Data")]
public class BuildingData : ScriptableObject
{
    public string buildingId;
    public string buildingName;
    public GameObject prefab;
    public Vector2Int gridSize = Vector2Int.one;
    public float powerConsumption;
    public List<BuildingCost> costs = new List<BuildingCost>();
}

[System.Serializable]
public class BuildingCost
{
    public ItemData item;
    public int amount = 1;
}
