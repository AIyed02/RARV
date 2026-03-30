using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;
using System.IO;
using UnityEngine.InputSystem;

public class EditorManager : WorkshopManager
{
    [SerializeField] private float createDistance = 1.0f;
    [SerializeField] private float poiHeight = 1.5f;
    [SerializeField] private LayerMask movableLayer;

    private MIR100Controller _mir100;
    private int _currentID = 0;
    private List<GameObject> _movableObjects = new List<GameObject>();

    protected override void Start()
    {
        base.Start();

        _mir100 = FindObjectOfType<MIR100Controller>();

        if (Player != null)
        {
            var playerInput = Player.GetComponent<PlayerInput>();
            if (playerInput != null)
                playerInput.actions.FindActionMap("Editor").Enable();
        }

        if (_pointOfInterestList.Count > 0)
            _currentID = _pointOfInterestList.Max(p => p.PointOfInterestData.Id) + 1;

        var allObjects = FindObjectsOfType<GameObject>();
        foreach (var obj in allObjects)
        {
            if (obj.layer == LayerMask.NameToLayer("Movable"))
                _movableObjects.Add(obj);
        }
    }

    public void CreateNewPointOfInterest(Vector3 playerPos, Vector3 playerForward)
    {
        var poiPosition = playerPos + playerForward.normalized * createDistance;
        poiPosition.y = poiHeight;

        var posStruct = new PositionStruct(poiPosition.x, poiPosition.z);

        var poi = Instantiate(PointOfInterestPrefab, poiPosition, PointOfInterestPrefab.transform.rotation);
        poi.InitializePOI(_currentID++, posStruct);

        _pointOfInterestList.Add(poi);
    }

    public void DeletePointOfInterest(int id)
    {
        var poi = GetPointOfInterestById(id);
        if (poi == null) return;

        _pointOfInterestList.Remove(poi);
        Destroy(poi.gameObject);
    }

    public void SavePointOfInterest(PointOfInterestStruct poiData)
    {
        var poi = GetPointOfInterestById(poiData.Id);
        if (poi == null) return;

        poi.PointOfInterestData = poiData;
    }

    private PointOfInterest GetPointOfInterestById(int id)
    {
        return _pointOfInterestList.FirstOrDefault(x => x.PointOfInterestData.Id == id);
    }

    public void SaveScene()
    {
        var poiStructList = new List<PointOfInterestStruct>();
        _pointOfInterestList.ForEach(x => poiStructList.Add(x.PointOfInterestData));

        var movableList = new List<MovableObjectStruct>();
        foreach (var obj in _movableObjects)
        {
            if (obj == null) continue;
            var pos = obj.transform.position;
            movableList.Add(new MovableObjectStruct(obj.name, pos.x, pos.y, pos.z));
        }

        var waypoints = _mir100 != null ? _mir100.GetWaypoints() : new List<WaypointStruct>();

        var data = new SceneData { POIs = poiStructList, Movables = movableList, Waypoints = waypoints };
        string json = JsonConvert.SerializeObject(data, Formatting.Indented);
        File.WriteAllText(_path, json);
    }
}