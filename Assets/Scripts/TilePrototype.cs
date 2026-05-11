using UnityEngine;
using System;

[Flags]
public enum SocketType
{
    None = 0,
    Road = 1,
    Grass = 2,
    Building = 4
}

[CreateAssetMenu(fileName = "TilePrototype", menuName = "City Generation/Tile Prototype")]
public class TilePrototype : ScriptableObject
{
    public string tileName;
    public GameObject prefab;
    public float weight = 1f;
    
    [Header("Rotation")]
    [Tooltip("Rotation in degrees: 0, 90, 180, or 270")]
    public int rotationDegrees = 0;
    
    [Header("Scaling")]
    public bool useCustomScale = false;
    public float customScale = 1f;
    
    [Header("4 Direction Sockets")]
    public SocketType northSocket;  // North
    public SocketType eastSocket;   // East
    public SocketType southSocket;  // South
    public SocketType westSocket;   // West

    [Header("Tile Type")]
    public TileType tileType;

    public SocketType GetSocket(Direction direction)
    {
        switch (direction)
        {
            case Direction.North: return northSocket;
            case Direction.East: return eastSocket;
            case Direction.South: return southSocket;
            case Direction.West: return westSocket;
            default: return SocketType.None;
        }
    }

    public bool CanConnect(TilePrototype other, Direction direction)
    {
        SocketType mySocket = GetSocket(direction);
        SocketType otherSocket = other.GetSocket(direction.Opposite());

        return (mySocket & otherSocket) != 0;
    }
    public float GetScale(float baseTileSize, float prefabDesignSize)
    {
        if (useCustomScale)
            return customScale;
        
        return baseTileSize / prefabDesignSize;
    }
    
    public Quaternion GetRotation()
    {
        return Quaternion.Euler(0, rotationDegrees, 0);
    }
}


public enum TileType
{
    Empty,
    RoadStraight,
    RoadCorner,
    RoadT,
    RoadIntersection,
    RoadDeadEnd,
    House,
    Park,
    Building
}