using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RecipeSlot : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] TMP_Text label;

    [SerializeField] RecipeListUI recipeListUI;
    private Recipe currentRecipe;

    public void Setup(Recipe recipe, RecipeListUI listUI)
    {
        currentRecipe = recipe;
        recipeListUI = listUI;

        icon.sprite = recipe.icon;
        label.text = recipe.recipeName;
    }

    public void onClickRecipe()
    {
        recipeListUI.SelectRecipe(currentRecipe);
    }
}