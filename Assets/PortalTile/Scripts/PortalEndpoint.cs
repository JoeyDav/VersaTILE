using UnityEngine;

public class PortalEndpoint : MonoBehaviour
{
    [Header("Linked Portal")]
    public PortalEndpoint pairedPortal;

    [Header("Laser Exit")]
    public Transform exitPoint;

    // Returns the location where the laser should appear.
    public Vector2 GetExitPosition()
    {
        if (exitPoint != null)
        {
            return exitPoint.position;
        }

        return transform.position;
    }

    // The ExitPoint's red X-axis controls the outgoing direction.
    public Vector2 GetExitDirection()
    {
        if (exitPoint != null)
        {
            return exitPoint.right.normalized;
        }

        return transform.right.normalized;
    }
}