using UnityEngine;

public class EnemyHealthBarFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 1.5f, 0);
    void LateUpdate() { if (target) transform.position = target.position + offset; }
}