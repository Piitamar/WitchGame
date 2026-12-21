using UnityEngine;

public class Attack : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject cakePrefab;
    [SerializeField] private Transform target;
    [SerializeField] private Transform throwPoint;
    [SerializeField] private PlayerController playerController;

    private void OnEnable()
    {
        playerController.OnAttack += ThrowCake;

    }

    private void OnDisable()
    {
        playerController.OnAttack -= ThrowCake;
    }

    void ThrowCake()
    {
        GameObject cake = Instantiate(
            cakePrefab,
            throwPoint.position,
            Quaternion.identity
        );

        Vector2 direction = (target.position - throwPoint.position).normalized;

        cake.GetComponent<CakeFly>().Launch(direction);
    }
}
