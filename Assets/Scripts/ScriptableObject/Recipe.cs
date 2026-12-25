using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct Ingredient
{
    public ItemData item;
    public int amount;
}

[CreateAssetMenu(fileName = "Recipe", menuName = "Scriptable Objects/Recipe")]
public class Recipe : ScriptableObject
{
    public string recipeName;
    public Sprite icon;
    public ItemData resultItem;
    public List<Ingredient> ingredients = new();
}