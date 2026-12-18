
using UnityEngine;
using UnityEngine.InputSystem;

public class Attack : MonoBehaviour
{
    [Header("References")]
    public GameObject cakePrefab;
    public Transform target;
    public Transform throwPoint;
    [SerializeField]private PlayerController playerController;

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

        cake.GetComponent<CakeProjectile>().Launch(direction);
    }
}
