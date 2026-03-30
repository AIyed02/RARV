using UnityEngine;
using UnityEngine.InputSystem;

public class EditorController : MonoBehaviour
{
    [SerializeField] private EditorManager editorManager;
    [SerializeField] private float maxDistance = 5f;
    [SerializeField] private LayerMask poiLayerMask;
    [SerializeField] private LayerMask movableLayerMask;
    [SerializeField] private LayerMask mir100LayerMask;

    private GameObject _selectedObject;

    public void OnAction(InputAction.CallbackContext context)
    {    
        Debug.Log("OnAction appelé ! performed=" + context.performed);
        if (!context.performed) return;
        if (!Camera.main) return;
        Debug.Log("Raycast lancé !");
        var cam = Camera.main.transform;

        if (_selectedObject != null)
        {
            _selectedObject = null;
            return;
        }

        // Clic sur un POI
        if (Physics.Raycast(cam.position, cam.forward, out var hitPOI, maxDistance, poiLayerMask))
        {
            var poi = hitPOI.collider.GetComponentInParent<PointOfInterest>();
            if (poi != null)
            {
                editorManager.DisplayPOI(poi.PointOfInterestData);
                return;
            }
        }

        /// Clic sur le MIR100
        if (Physics.Raycast(cam.position, cam.forward, out var hitMIR, maxDistance, mir100LayerMask))
        {
            Debug.Log("MIR100 touché : " + hitMIR.collider.gameObject.name);
            var mir = hitMIR.collider.GetComponentInParent<MIR100Controller>();
            if (mir != null)
            {
                mir.AddWaypoint(cam.position);
                Debug.Log("Waypoint ajouté !");
                return;
            }
        }
        else
        {
                Debug.Log("MIR100 non détecté !");
        }

        // Clic sur un objet déplaçable
        if (Physics.Raycast(cam.position, cam.forward, out var hitMovable, maxDistance, movableLayerMask))
        {
            _selectedObject = hitMovable.collider.gameObject;
        }
    }

    private void Update()
    {
        if (_selectedObject == null) return;
        if (!Camera.main) return;

        var cam = Camera.main.transform;
        var forward = new Vector3(cam.forward.x, 0, cam.forward.z).normalized;
        var targetPos = cam.position + forward * 2f;
        targetPos.y = _selectedObject.transform.position.y;
        _selectedObject.transform.position = targetPos;
    }

    public void OnCreate(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        if (!Camera.main) return;

        var cam = Camera.main.transform;
        editorManager.CreateNewPointOfInterest(cam.position, cam.forward);
    }

    public void OnSave(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        editorManager.SaveScene();
    }
}