using UnityEngine;

public class CookToggle : MonoBehaviour
{
    [SerializeField] private GameObject cookPanel;
    public void ToggleCookPanel()
    {
        cookPanel.SetActive(!cookPanel.activeSelf);
    }
}
