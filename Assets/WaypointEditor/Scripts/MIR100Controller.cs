using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MIR100Controller : MonoBehaviour
{
    [SerializeField] private float speed = 2f;

    private List<Vector3> _waypoints = new List<Vector3>();
    private int _currentWaypoint = 0;
    private bool _isMoving = false;

    public void AddWaypoint(Vector3 position)
    {
        var waypoint = new Vector3(position.x, transform.position.y, position.z);
        _waypoints.Add(waypoint);
        Debug.Log("Waypoint ajouté : " + waypoint);
    }

    public void SetWaypoints(List<WaypointStruct> waypoints)
    {
        _waypoints.Clear();
        foreach (var w in waypoints)
            _waypoints.Add(new Vector3(w.X, w.Y, w.Z));
    }

    public List<WaypointStruct> GetWaypoints()
    {
        var list = new List<WaypointStruct>();
        foreach (var w in _waypoints)
            list.Add(new WaypointStruct(w.x, w.y, w.z));
        return list;
    }

    public void StartMoving()
    {   
        Debug.Log("StartMoving appelé ! Waypoints : " + _waypoints.Count);
        if (_waypoints.Count == 0) return;
        _isMoving = true;
        _currentWaypoint = 0;
    }

    public void StopMoving()
    {
        _isMoving = false;
    }

    private void Update()
    {
        if (!_isMoving || _waypoints.Count == 0) return;

        var target = _waypoints[_currentWaypoint];
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) < 0.1f)
        {
            _currentWaypoint++;
            if (_currentWaypoint >= _waypoints.Count)
                _isMoving = false;
        }
    }
}