using System;
using System.Collections.Generic;

[Serializable]
public struct PositionStruct
{
    public float x, y;

    public PositionStruct(float x, float y)
    {
        this.x = x;
        this.y = y;
    }
}

[Serializable]
public struct PointOfInterestStruct
{
    public int Id;
    public PositionStruct Position;
    public string Title;
    public string Description;

    public PointOfInterestStruct(int id, PositionStruct position, string title = "Default Title", string description = "Default Text")
    {
        Id = id;
        Position = position;
        Title = title;
        Description = description;
    }
}

[Serializable]
public struct MovableObjectStruct
{
    public string Name;
    public float X, Y, Z;

    public MovableObjectStruct(string name, float x, float y, float z)
    {
        Name = name;
        X = x;
        Y = y;
        Z = z;
    }
}

[Serializable]
public struct WaypointStruct
{
    public float X, Y, Z;

    public WaypointStruct(float x, float y, float z)
    {
        X = x;
        Y = y;
        Z = z;
    }
}

[Serializable]
public class SceneData
{
    public List<PointOfInterestStruct> POIs;
    public List<MovableObjectStruct> Movables;
    public List<WaypointStruct> Waypoints;
}