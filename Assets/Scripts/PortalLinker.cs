using UnityEngine;

// Put this on the fixed Portal IN. When the camera's portal tile shows up on the board,
// it links this portal to it, so the laser comes out of wherever that tile is.
[RequireComponent(typeof(PortalEndpoint))]
public class PortalLinker : MonoBehaviour
{
    private PortalEndpoint self;

    void Awake()
    {
        self = GetComponent<PortalEndpoint>();
    }

    void Update()
    {
        // Already linked to a portal that is still on the board
        if (self.pairedPortal != null && self.pairedPortal.isActiveAndEnabled) return;

        self.pairedPortal = null;
        foreach (PortalEndpoint portal in FindObjectsByType<PortalEndpoint>(FindObjectsSortMode.None))
        {
            if (portal != self)
            {
                self.pairedPortal = portal;
                break;
            }
        }
    }
}
