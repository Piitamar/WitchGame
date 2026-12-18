using UnityEngine;
using UnityEngine.UI;

public class Healthbar : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private Image fill;

    private void Update()
    {
        fill.fillAmount =
            health.HPcurrent / health.HPfull;
    }
}
