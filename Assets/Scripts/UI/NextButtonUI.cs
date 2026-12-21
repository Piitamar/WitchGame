using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class nextButtonUI : MonoBehaviour
{
    [SerializeField] private GameObject nextButton;
    [SerializeField] private WinloseLabelUI winloseLabelUI;
    private TMP_Text label;

    private void Awake()
    {
        label = nextButton.GetComponent<TMP_Text>();
        nextButton.SetActive(false);
    }

    private void OnEnable()
    {
        winloseLabelUI.GameOverEvent += ShowNextButton;
    }

    private void OnDisable()
    {
        winloseLabelUI.GameOverEvent -= ShowNextButton;
    }

    void ShowNextButton()
    {
        nextButton.SetActive(true);
    }

}  