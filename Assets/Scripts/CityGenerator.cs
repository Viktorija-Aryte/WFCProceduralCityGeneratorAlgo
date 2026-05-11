using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class CityGenerator : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private int gridWidth = 20;
    [SerializeField] private int gridHeight = 20;
    [SerializeField] private float tileSize = 10f;
    
    [Header("Prefab Settings")]
    [SerializeField] private float prefabDesignSize = 10f;
    [SerializeField] private bool autoScalePrefabs = true;
    [SerializeField] private bool useWrapperForRotation = true;

    [Header("Tile Prototypes")]
    [SerializeField] private List<TilePrototype> tilePrototypes;

    [Header("Generation Settings")]
    [SerializeField] private int seed = 0;
    [SerializeField] private bool randomSeed = true;

    [Header("Visualization")]
    [SerializeField] private bool showDebugGizmos = true;
    [SerializeField] private bool showRotationDebug = true;

    [Header("House Variation")]
    [SerializeField] private bool useHouseHeightVariation = true;
    
    [Header("Show performance Tracking")]
    [SerializeField] private bool trackPerformance = true;
    [SerializeField] private bool logPerformanceToConsole = true;
    [SerializeField] private bool showPerformanceUI = true;
    
    
    
    private WaveFunctionCollapse wfc;
    private GameObject cityContainer;
    private System.Random heightRand;

    private Dictionary<GameObject, Bounds> prefabBounds = new Dictionary<GameObject, Bounds>();
    
    // Performance tracking
    private PerfTracking lastMetrics;
    private Stopwatch performanceStopwatch;
    private long initialMemory;
    private long peakMemory;
    private int objectCount;

    void Start()
    {
        GenerateCity();
    }

    [ContextMenu("Generate City")]
    public void GenerateCity()
    {
        if (trackPerformance)
        {
            InitializePerformanceTracking();
        }
        
        if (cityContainer != null)
            DestroyImmediate(cityContainer);

        cityContainer = new GameObject("Generated City");
        cityContainer.transform.SetParent(transform);

        int useSeed = randomSeed ? Random.Range(0, 100000) : seed;
        Debug.Log($"Generating city with seed: {useSeed}");
        heightRand = new System.Random(useSeed);

        prefabBounds.Clear();
        
        // Start timing WFC
        if (trackPerformance) performanceStopwatch.Start();
        
        wfc = new WaveFunctionCollapse(gridWidth, gridHeight, tilePrototypes, useSeed);
        bool success = wfc.Run();

        if (success)
        {
            Debug.Log("City generation successful!");
            InstantiateTiles();
            
            // Stop timing and finalize metrics
            if (trackPerformance)
            {
                FinalizePerformanceTracking();
            }
        }
        else
        {
            Debug.LogError("City generation failed!");
            if (trackPerformance)
            {
                performanceStopwatch.Stop();
            }
        }
    }
    private void InitializePerformanceTracking()
    {
        performanceStopwatch = new Stopwatch();
        System.GC.Collect();
        System.GC.WaitForPendingFinalizers();
        System.GC.Collect();
        initialMemory = System.GC.GetTotalMemory(false);
        peakMemory = initialMemory;
        objectCount = 0;
        lastMetrics = new PerfTracking();
    }
    
    private void FinalizePerformanceTracking()
    {
        performanceStopwatch.Stop();
        
        lastMetrics.totalExecutionTime = (float)performanceStopwatch.Elapsed.TotalSeconds;
        lastMetrics.totalObjects = objectCount;
        lastMetrics.peakMemoryBytes = peakMemory - initialMemory;
        lastMetrics.Calculate();

        if (logPerformanceToConsole)
        {
            Debug.Log(lastMetrics.GetFormattedReport());
        }
    }
    private void UpdatePeakMemory()
    {
        long currentMemory = System.GC.GetTotalMemory(false);
        if (currentMemory > peakMemory)
        {
            peakMemory = currentMemory;
        }
    }

    private void InstantiateTiles()
    {
        float scaleFactor = autoScalePrefabs ? tileSize / prefabDesignSize : 1f;
        
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                TilePrototype tile = wfc.GetTile(x, y);
                
                if (tile != null && tile.prefab != null)
                {
                    Vector3 position = new Vector3(x * tileSize, 0, y * tileSize);
                    
                    if (useWrapperForRotation)
                    {
                        // Method 1: Use wrapper (more reliable)
                        GameObject tileWrapper = new GameObject($"{tile.tileName} ({x}, {y}) [{tile.rotationDegrees}°]");
                        tileWrapper.transform.SetParent(cityContainer.transform);
                        tileWrapper.transform.position = position;
                        tileWrapper.transform.rotation = Quaternion.Euler(0, tile.rotationDegrees, 0);

                        Vector3 scale = Vector3.one * tileSize;
                        scale.y /= tileSize;
                        if (useHouseHeightVariation && CheckIfBuilding(tile))
                        {
                            var heighscale = GetRandomHeight();
                            scale.y *= (heighscale * 10.0f);
                        }

                        tileWrapper.transform.localScale = scale;
                        
                        GameObject tileObject = Instantiate(tile.prefab, tileWrapper.transform);
                        tileObject.transform.localPosition = Vector3.zero;
                        tileObject.transform.localRotation = Quaternion.identity;
                        tileObject.transform.localScale = Vector3.one;
                        
                        if (trackPerformance)
                        {
                            objectCount++;
                            UpdatePeakMemory();
                        }
                    }
                    else
                    {
                        // Method 2: Direct rotation
                        Quaternion rotation = Quaternion.Euler(0, tile.rotationDegrees, 0);
                        GameObject tileObject = Instantiate(tile.prefab, position, rotation, cityContainer.transform);
                        tileObject.name = $"{tile.tileName} ({x}, {y}) [{tile.rotationDegrees}°]";
                        var temp = tileObject.transform.localScale;
                        tileObject.transform.localScale = new Vector3(temp.x * tileSize, temp.y, temp.z * tileSize);
                        if (trackPerformance)
                        {
                            objectCount++;
                            UpdatePeakMemory();
                        }
                    }
                    
                    if (showRotationDebug && tile.rotationDegrees != 0)
                    {
                        Debug.Log($"Placed {tile.tileName} at ({x},{y}) with rotation {tile.rotationDegrees}°");
                    }
                }
            }
        }
        
        Debug.Log($"Instantiated {gridWidth * gridHeight} tiles with scale factor: {scaleFactor}");
    }
    private Bounds GetPrefabBounds(GameObject prefab)
    {
        if (prefabBounds.ContainsKey(prefab))
            return prefabBounds[prefab];

        // Temporarily instantiate to get bounds
        GameObject temp = Instantiate(prefab);
        temp.transform.position = Vector3.zero;
        temp.transform.rotation = Quaternion.identity;
        temp.transform.localScale = Vector3.one;

        Bounds bounds = CalculateBounds(temp);
        
        DestroyImmediate(temp);
        
        prefabBounds[prefab] = bounds;
        return bounds;
    }
    private Bounds CalculateBounds(GameObject obj)
    {
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
        
        if (renderers.Length == 0)
        {
            Debug.LogWarning($"No renderers found on {obj.name}, using default bounds");
            return new Bounds(Vector3.zero, Vector3.one * prefabDesignSize);
        }

        Bounds bounds = renderers[0].bounds;
        
        for (int i = 1; i < renderers.Length; i++)
        {
            bounds.Encapsulate(renderers[i].bounds);
        }

        return bounds;
    }
    private bool CheckIfBuilding(TilePrototype tile)
    {
        return tile.tileType == TileType.House;
    }

    private float GetRandomHeight()
    {
        return Mathf.Lerp(0.7f, 1.3f, (float) heightRand.NextDouble());
    }

    public PerfTracking GetLastMetrics()
    {
        return lastMetrics;
    }
    
    private string FormatBytes(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB" };
        double len = bytes;
        int order = 0;
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len = len / 1024;
        }
        return $"{len:F2} {sizes[order]}";
    }
    private void OnDrawGizmos()
    {
        if (!showDebugGizmos || wfc == null)
            return;

        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                Vector3 center = new Vector3(x * tileSize, 0, y * tileSize);
                
                // Draw grid
                Gizmos.color = Color.gray;
                Gizmos.DrawWireCube(center, new Vector3(tileSize * 0.9f, 0.1f, tileSize * 0.9f));

                TilePrototype tile = wfc.GetTile(x, y);
                if (tile != null)
                {
                    // Draw tile
                    Gizmos.color = GetColorForTileType(tile.tileType);
                    Gizmos.DrawCube(center, new Vector3(tileSize * 0.8f, 0.1f, tileSize * 0.8f));

                    // Draw direction indicators
                    DrawConnectionGizmo(center, tile, Direction.North);
                    DrawConnectionGizmo(center, tile, Direction.East);
                    DrawConnectionGizmo(center, tile, Direction.South);
                    DrawConnectionGizmo(center, tile, Direction.West);
                    
                    // Draw rotation indicator
                    if (showRotationDebug && tile.rotationDegrees != 0)
                    {
                        Gizmos.color = Color.yellow;
                        Vector3 rotDir = Quaternion.Euler(0, tile.rotationDegrees, 0) * Vector3.forward;
                        Gizmos.DrawRay(center, rotDir * tileSize * 0.3f);
                    }
                }
            }
        }
    }

    private void DrawConnectionGizmo(Vector3 center, TilePrototype tile, Direction dir)
    {
        SocketType socket = tile.GetSocket(dir);
        if (socket == SocketType.None)
            return;

        Vector3 offset = dir.ToVector3() * tileSize * 0.4f;
        
        Gizmos.color = socket.HasFlag(SocketType.Road) ? Color.black : Color.green;
        Gizmos.DrawSphere(center + offset, 0.3f);
    }

    private Color GetColorForTileType(TileType type)
    {
        switch (type)
        {
            case TileType.RoadStraight:
            case TileType.RoadCorner:
            case TileType.RoadT:
            case TileType.RoadIntersection:
            case TileType.RoadDeadEnd:
                return new Color(0.3f, 0.3f, 0.3f);
            case TileType.House:
                return new Color(0.8f, 0.6f, 0.4f);
            case TileType.Building:
                return new Color(0.5f, 0.5f, 0.7f);
            case TileType.Park:
                return new Color(0.2f, 0.8f, 0.2f);
            default:
                return new Color(0.4f, 0.7f, 0.4f);
        }
    }

#if UNITY_EDITOR
    [ContextMenu("Auto-Populate Prototypes")]
    private void AutoPopulatePrototypes()
    {
        string prototypePath = "Assets/TilePrototypes";
        string[] guids = UnityEditor.AssetDatabase.FindAssets("t:TilePrototype", new[] { prototypePath });
        
        tilePrototypes.Clear();
        
        foreach (string guid in guids)
        {
            string assetPath = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
            TilePrototype prototype = UnityEditor.AssetDatabase.LoadAssetAtPath<TilePrototype>(assetPath);
            
            if (prototype != null)
            {
                tilePrototypes.Add(prototype);
            }
        }
        
        Debug.Log($"Added {tilePrototypes.Count} prototypes to generator");
        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif
}
