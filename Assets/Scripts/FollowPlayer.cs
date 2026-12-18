
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public Transform witch;
    public float offsetX = 0f;

    void LateUpdate()
    {
        transform.position = new Vector3(
            witch.position.x + offsetX,
            transform.position.y,
            transform.position.z
        );
    }
}
