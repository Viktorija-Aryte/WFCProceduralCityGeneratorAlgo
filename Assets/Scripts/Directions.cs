using UnityEngine;
public enum Direction
{
    North = 0,
    East = 1,
    South = 2,
    West = 3
}

public static class DirectionExtensions
{
    public static Vector2Int ToVector(this Direction dir)
    {
        switch (dir)
        {
            case Direction.North: return new Vector2Int(0, 1);
            case Direction.East: return new Vector2Int(1, 0);
            case Direction.South: return new Vector2Int(0, -1);
            case Direction.West: return new Vector2Int(-1, 0);
            default: return Vector2Int.zero;
        }
    }
    public static Vector3 ToVector3(this Direction dir)
    {
        switch (dir)
        {
            case Direction.North: return Vector3.forward;  // (0, 0, 1)
            case Direction.East:  return Vector3.right;    // (1, 0, 0)
            case Direction.South: return Vector3.back;     // (0, 0, -1)
            case Direction.West:  return Vector3.left;     // (-1, 0, 0)
            default: return Vector3.zero;
        }
    }
    public static Direction Opposite(this Direction dir)
    {
        return (Direction)(((int)dir + 2) % 4);
    }
}