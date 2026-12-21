using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Inventory", menuName = "Scriptable Objects/Inventory")]
public class ItemData : ScriptableObject
{
    public string Name;
    public Sprite Icon;
    public int MaxQuantity;

}
