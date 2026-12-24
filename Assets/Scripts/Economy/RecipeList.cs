using System.Collections.Generic;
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
        selectedRecipe = recipe;

        // update recipe UI
        recipeIcon.sprite = recipe.icon;
        recipeName.text = recipe.recipeName;

        // Clear old ingredients
        foreach (Transform child in indigrientPanel)
        {
            Destroy(child.gameObject);
        }

        // Show new ingredients
        foreach (var ingredient in recipe.ingredients)
        {
            IndigrientSlot slot = Instantiate(
                indigrientSlot,
                indigrientPanel
            );

            slot.Setup(ingredient);
        }
    }
}
