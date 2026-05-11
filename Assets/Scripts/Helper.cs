using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class TilePrototypeSetup : MonoBehaviour
{
#if UNITY_EDITOR
    [MenuItem("Assets/Create/City Generation/Create 4-Direction Tile Set")]
    public static void CreateDefaultTileSet()
    {
        string path = "Assets/TilePrototypes";
        
        if (!AssetDatabase.IsValidFolder(path))
            AssetDatabase.CreateFolder("Assets", "TilePrototypes");

        // Grass/Empty
        CreateTile(path, "Grass", 
            SocketType.Grass, SocketType.Grass, SocketType.Grass, SocketType.Grass,
            TileType.Empty, 5f);

        // Road Straight - Vertical (North-South)
        CreateTile(path, "Road_NS", 
            SocketType.Road, SocketType.Grass, SocketType.Road, SocketType.Grass,
            TileType.RoadStraight, 2f);

        // Road Straight - Horizontal (East-West)
        CreateTile(path, "Road_EW", 
            SocketType.Grass, SocketType.Road, SocketType.Grass, SocketType.Road,
            TileType.RoadStraight, 2f);

        // 4 Corner variants
        CreateTile(path, "Road_Corner_NE", 
            SocketType.Road, SocketType.Road, SocketType.Grass, SocketType.Grass,
            TileType.RoadCorner, 1f);

        CreateTile(path, "Road_Corner_SE", 
            SocketType.Grass, SocketType.Road, SocketType.Road, SocketType.Grass,
            TileType.RoadCorner, 1f);

        CreateTile(path, "Road_Corner_SW", 
            SocketType.Grass, SocketType.Grass, SocketType.Road, SocketType.Road,
            TileType.RoadCorner, 1f);

        CreateTile(path, "Road_Corner_NW", 
            SocketType.Road, SocketType.Grass, SocketType.Grass, SocketType.Road,
            TileType.RoadCorner, 1f);

        // 4 T-Junction variants (missing one direction)
        CreateTile(path, "Road_T_NoNorth", 
            SocketType.Grass, SocketType.Road, SocketType.Road, SocketType.Road,
            TileType.RoadT, 0.5f);

        CreateTile(path, "Road_T_NoEast", 
            SocketType.Road, SocketType.Grass, SocketType.Road, SocketType.Road,
            TileType.RoadT, 0.5f);

        CreateTile(path, "Road_T_NoSouth", 
            SocketType.Road, SocketType.Road, SocketType.Grass, SocketType.Road,
            TileType.RoadT, 0.5f);

        CreateTile(path, "Road_T_NoWest", 
            SocketType.Road, SocketType.Road, SocketType.Road, SocketType.Grass,
            TileType.RoadT, 0.5f);

        // 4-way Intersection (all 4 directions)
        CreateTile(path, "Road_Intersection", 
            SocketType.Road, SocketType.Road, SocketType.Road, SocketType.Road,
            TileType.RoadIntersection, 0.2f);

        // 4 Dead End variants (only one direction)
        CreateTile(path, "Road_End_N", 
            SocketType.Road, SocketType.Grass, SocketType.Grass, SocketType.Grass,
            TileType.RoadDeadEnd, 0.3f);

        CreateTile(path, "Road_End_E", 
            SocketType.Grass, SocketType.Road, SocketType.Grass, SocketType.Grass,
            TileType.RoadDeadEnd, 0.3f);

        CreateTile(path, "Road_End_S", 
            SocketType.Grass, SocketType.Grass, SocketType.Road, SocketType.Grass,
            TileType.RoadDeadEnd, 0.3f);

        CreateTile(path, "Road_End_W", 
            SocketType.Grass, SocketType.Grass, SocketType.Grass, SocketType.Road,
            TileType.RoadDeadEnd, 0.3f);

        // House (grass on all 4 sides)
        CreateTile(path, "House", 
            SocketType.Grass, SocketType.Grass, SocketType.Grass, SocketType.Grass,
            TileType.House, 3f);

        Debug.Log($"Created 4-direction tile set in {path}");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private static void CreateTile(string path, string name, 
        SocketType north, SocketType east, SocketType south, SocketType west,
        TileType type, float weight)
    {
        TilePrototype tile = ScriptableObject.CreateInstance<TilePrototype>();
        tile.tileName = name;
        tile.northSocket = north;
        tile.eastSocket = east;
        tile.southSocket = south;
        tile.westSocket = west;
        tile.tileType = type;
        tile.weight = weight;

        AssetDatabase.CreateAsset(tile, $"{path}/{name}.asset");
    }
#endif
}
