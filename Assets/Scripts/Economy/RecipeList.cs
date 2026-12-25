using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class RecipeListUI : MonoBehaviour
{
    // show recipes
    [SerializeField] List<Recipe> recipes;
    [SerializeField] RecipeSlot slotPrefab;
    [SerializeField] Transform recipePanel;
    [SerializeField] Image rightPanel;

    // change selected recipe 
    public Recipe selectedRecipe;
    [SerializeField] UnityEngine.UI.Image recipeIcon;
    [SerializeField] TMPro.TMP_Text recipeName;

    // indigredients 
    [SerializeField] IndigrientSlot indigrientSlot;
    [SerializeField] Transform indigrientPanel;

    // change quantity to make
    private int craftAmount = 1;
    [SerializeField] TMPro.TMP_Text craftAmountText;
    List<IndigrientSlot> ingredientSlots = new();

    // Crafting
    private InventoryList inventoryList;

    private void Awake()
    {
        inventoryList = InventoryList.Instance;
    }

    void Start()
    {
        rightPanel.gameObject.SetActive(false);
        foreach (var recipe in recipes)
        {
            RecipeSlot slot = Instantiate(slotPrefab, recipePanel);
            slot.Setup(recipe, this);
        }
    }

    public void SelectRecipe(Recipe recipe)
    {
        rightPanel.gameObject.SetActive(true);
        craftAmount = 1;
        selectedRecipe = recipe;


        // update recipe UI
        recipeIcon.sprite = recipe.icon;
        recipeName.text = recipe.recipeName;

        // Clear old ingredients
        foreach (Transform child in indigrientPanel)
        {
            Destroy(child.gameObject);
        }
        ingredientSlots.Clear();

        // Show new ingredients
        foreach (var ingredient in recipe.ingredients)
        {
            IndigrientSlot slot = Instantiate(
                indigrientSlot,
                indigrientPanel
            );

            slot.Setup(ingredient);
            ingredientSlots.Add(slot);

        }
        UpdateIngredients();
    }

    public void AddQuantityMake()
    {
        if (selectedRecipe != null)
        {
            craftAmount += 1;
            UpdateIngredients();
        }
    }

    public void SubtractQuantityMake()
    {
        if (selectedRecipe != null && craftAmount > 1)
        {
            craftAmount -= 1;
            UpdateIngredients();
        }
    }

    public void UpdateIngredients()
    {
        craftAmountText.text = craftAmount.ToString();

        for (int i = 0; i < ingredientSlots.Count; i++)
        {
            int totalAmount = selectedRecipe.ingredients[i].amount * craftAmount;

            ingredientSlots[i].UpdateAmount(totalAmount);
        }
    }

    public void CraftSelectedRecipe()
    {
        if (selectedRecipe == null)
            return;

        bool craftable = true;

        // 1. Check ingredients
        foreach (var ingredient in selectedRecipe.ingredients)
        {
            int requiredAmount = ingredient.amount * craftAmount;

            if (!inventoryList.HasItem(ingredient.item, requiredAmount))
            {
                craftable = false;
                break;
            }
        }

        // 2. Stop if not enough ingredients
        if (!craftable)
        {
            Debug.Log("Not enough ingredients!");
            return;
        }

        // 3. Remove ingredients
        foreach (var ingredient in selectedRecipe.ingredients)
        {
            int requiredAmount = ingredient.amount * craftAmount;

            inventoryList.RemoveItem(
                ingredient.item,
                requiredAmount
            );
        }

        // 4. Add crafted items
        inventoryList.AddItem(new InventorySlot
        {
            item = selectedRecipe.resultItem,
            quantity = craftAmount
        });
        Debug.Log($"Crafted {craftAmount} x {selectedRecipe.resultItem.Name}");

        // 5. Reset quantity
        craftAmount = 1;
        UpdateIngredients();
    }
}
