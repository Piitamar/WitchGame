using UnityEngine;
using System.Collections;

public class MonsterFoodAttack : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject cakePrefab;
    [SerializeField] private Transform player;
    [SerializeField] private Transform throwPoint;

    [Header("Throw Settings")]
    [SerializeField] private float minDelay = 2f;
    [SerializeField] private float maxDelay = 5f;

    void Start()
    {
        StartCoroutine(ThrowRoutine());
    }
    IEnumerator ThrowRoutine()
    {
        while (true)
        {
            float delay = Random.Range(minDelay, maxDelay);
            yield return new WaitForSeconds(delay);

            ThrowCake();
        }
    }

    void ThrowCake()
    {
        GameObject cake = Instantiate(
            cakePrefab,
            throwPoint.position,
            Quaternion.identity
        );

        Vector2 direction = (player.position - throwPoint.position).normalized;

        // Ép bánh bay từ phải sang trái
        if (direction.x > 0)
        {
            direction.x = -direction.x;
            direction.Normalize();
        }

        cake.GetComponent<CakeFly>().Launch(direction);
    }
}
