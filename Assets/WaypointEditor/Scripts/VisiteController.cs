using UnityEngine;
using UnityEngine.InputSystem;

public class VisiteController : MonoBehaviour
{
    [SerializeField] private VisiteManager visiteManager;
    [SerializeField] private float maxDistance = 5f;
    [SerializeField] private LayerMask poiLayerMask;

    public void OnAction(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        if (!Camera.main) return;

        var cam = Camera.main.transform;

        if (Physics.Raycast(cam.position, cam.forward, out var hit, maxDistance, poiLayerMask))
        {
            var poi = hit.collider.GetComponentInParent<PointOfInterest>();
            if (poi != null)
                visiteManager.DisplayPOI(poi.PointOfInterestData);
        }
    }
}