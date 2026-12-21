using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System;


public class WinloseLabelUI : MonoBehaviour
{
    // UI references
    [SerializeField] private GameObject winloseUIlabel;
    [SerializeField] private Health playerHealth;
    [SerializeField] private Health cakeMonsterHealth;
    private TMP_Text label;
    public event Action GameOverEvent;

    private void Awake()
    {
        label = winloseUIlabel.GetComponent<TMP_Text>(); 
        winloseUIlabel.SetActive(false);
    }

    private void OnEnable()
    {
        if (playerHealth != null)
            playerHealth.DeathEvent += HandlePlayerDeath;
        if (cakeMonsterHealth != null)
            cakeMonsterHealth.DeathEvent += HandleCakeMonsterDeath;
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.DeathEvent -= HandlePlayerDeath;
        if (cakeMonsterHealth != null)
            cakeMonsterHealth.DeathEvent -= HandleCakeMonsterDeath;
    }

    private void HandlePlayerDeath()
    {
        StartCoroutine(ShowResult("You Lose!"));
        GameOverEvent?.Invoke();
    }

    private void HandleCakeMonsterDeath()
    {
        StartCoroutine(ShowResult("You Win!"));
        GameOverEvent?.Invoke();
    }

    private IEnumerator ShowResult(string message)
    {
        winloseUIlabel.SetActive(true);
        label.text = message;

        yield return new WaitForSeconds(3f);

        winloseUIlabel.SetActive(false);
    }
}
