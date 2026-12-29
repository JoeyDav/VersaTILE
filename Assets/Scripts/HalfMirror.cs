using UnityEngine;

public class HalfMirror : MonoBehaviour
{

    public Vector2 localFaceNormal = new Vector2(1, 1);

    public Vector2 WorldNormal =>
        ((Vector2)transform.TransformDirection(localFaceNormal)).normalized;

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(transform.position, (Vector2)transform.position + WorldNormal);
    }
}
