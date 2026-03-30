using System.Collections;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

public class WorkshopManager : MonoBehaviour
{
    public WorkshopWindow Window;
    public PointOfInterest PointOfInterestPrefab;
    public string ConfigFileName = "Configuration.json";
    public GameObject Player;

    protected List<PointOfInterest> _pointOfInterestList = new List<PointOfInterest>();
    protected string _path;

    protected virtual void Start()
    {
        _path = Path.Combine(Application.streamingAssetsPath, ConfigFileName);
        StartCoroutine(LoadSceneDelayed());
    }

    private IEnumerator LoadSceneDelayed()
    {
        yield return null; // attend une frame
        LoadScene();
    }

    public void LoadScene()
    {
        if (!File.Exists(_path)) return;

        string json = File.ReadAllText(_path);
        var data = JsonConvert.DeserializeObject<SceneData>(json);
        if (data == null) return;

        if (data.POIs != null)
        {
            foreach (var poiData in data.POIs)
            {
                var poi = Instantiate(PointOfInterestPrefab);
                poi.PointOfInterestData = poiData;
                _pointOfInterestList.Add(poi);
            }
        }

        if (data.Movables != null)
        {
            foreach (var movable in data.Movables)
            {
                var obj = GameObject.Find(movable.Name);
                if (obj != null)
                    obj.transform.position = new Vector3(movable.X, movable.Y, movable.Z);
            }
        }
        // Charge les waypoints MIR100
        if (data.Waypoints != null && data.Waypoints.Count > 0)
        {
            var mir = FindObjectOfType<MIR100Controller>();
            if (mir != null)
            {
                mir.SetWaypoints(data.Waypoints);
                mir.StartMoving();
            }
        }
    }

    public void DisplayPOI(PointOfInterestStruct poiInfo)
    {
        Window.FillData(poiInfo);
        Window.gameObject.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (Player) Player.SetActive(false);
    }

    public void HidePOI()
    {
        Window.gameObject.SetActive(false);
        if (Player) Player.SetActive(true);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}