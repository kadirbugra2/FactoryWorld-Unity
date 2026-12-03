// FactoryWorld prototipi için temel eşya tanım ScriptableObject sınıfı.
using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "FactoryWorld/Item Data")]
public class ItemData : ScriptableObject
{
    public string itemId;
    public string itemName;
    public string description;
    public Sprite icon;
    public Color color = Color.white;
    public ItemCategory category;

    public enum ItemCategory { RawMaterial, ProcessedMaterial, Component, Science }
}
