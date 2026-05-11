using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class WaveFunctionCollapse
{
    private Cell[,] grid;
    private int width;
    private int height;
    private List<TilePrototype> tilePrototypes;
    private System.Random random;

    public WaveFunctionCollapse(int width, int height, List<TilePrototype> prototypes, int seed = 0)
    {
        this.width = width;
        this.height = height;
        this.tilePrototypes = prototypes;
        this.random = seed == 0 ? new System.Random() : new System.Random(seed);
        
        InitializeGrid();
    }

    private void InitializeGrid()
    {
        grid = new Cell[width, height];
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                grid[x, y] = new Cell(tilePrototypes);
            }
        }
    }

    public bool Run()
    {
        int iterations = 0;
        int maxIterations = width * height * 10;

        while (!IsCollapsed() && iterations < maxIterations)
        {
            Vector2Int? coords = GetLowestEntropyCell();
            
            if (!coords.HasValue)
                return false;

            CollapseCell(coords.Value);
            Propagate(coords.Value);

            iterations++;
        }

        return IsCollapsed();
    }

    private Vector2Int? GetLowestEntropyCell()
    {
        int minEntropy = int.MaxValue;
        List<Vector2Int> candidates = new List<Vector2Int>();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Cell cell = grid[x, y];
                if (cell.IsCollapsed)
                    continue;

                int entropy = cell.GetEntropy();
                
                if (entropy == 0)
                    return null;

                if (entropy < minEntropy)
                {
                    minEntropy = entropy;
                    candidates.Clear();
                    candidates.Add(new Vector2Int(x, y));
                }
                else if (entropy == minEntropy)
                {
                    candidates.Add(new Vector2Int(x, y));
                }
            }
        }

        if (candidates.Count == 0)
            return null;

        return candidates[random.Next(candidates.Count)];
    }

    private void CollapseCell(Vector2Int coords)
    {
        Cell cell = grid[coords.x, coords.y];
        cell.Collapse(random);
    }

    private void Propagate(Vector2Int start)
    {
        Stack<Vector2Int> stack = new Stack<Vector2Int>();
        stack.Push(start);

        while (stack.Count > 0)
        {
            Vector2Int current = stack.Pop();
            
            // Check all 4 cardinal directions
            foreach (Direction dir in System.Enum.GetValues(typeof(Direction)))
            {
                Vector2Int neighborPos = current + dir.ToVector();
                
                if (!IsValid(neighborPos))
                    continue;

                if (Constrain(current, neighborPos, dir))
                {
                    stack.Push(neighborPos);
                }
            }
        }
    }

    private bool Constrain(Vector2Int source, Vector2Int target, Direction direction)
    {
        Cell sourceCell = grid[source.x, source.y];
        Cell targetCell = grid[target.x, target.y];

        if (targetCell.IsCollapsed)
            return false;

        bool changed = false;
        List<TilePrototype> validTiles = new List<TilePrototype>();

        foreach (TilePrototype targetTile in targetCell.PossibleTiles)
        {
            bool isValid = false;
            
            foreach (TilePrototype sourceTile in sourceCell.PossibleTiles)
            {
                if (sourceTile.CanConnect(targetTile, direction))
                {
                    isValid = true;
                    break;
                }
            }

            if (isValid)
                validTiles.Add(targetTile);
        }

        if (validTiles.Count < targetCell.PossibleTiles.Count)
        {
            targetCell.PossibleTiles = validTiles;
            changed = true;
        }

        return changed;
    }

    private bool IsValid(Vector2Int coords)
    {
        return coords.x >= 0 && coords.x < width && coords.y >= 0 && coords.y < height;
    }

    private bool IsCollapsed()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (!grid[x, y].IsCollapsed)
                    return false;
            }
        }
        return true;
    }

    public TilePrototype GetTile(int x, int y)
    {
        if (x < 0 || x >= width || y < 0 || y >= height)
            return null;
        
        return grid[x, y].CollapsedTile;
    }

    public Cell[,] GetGrid()
    {
        return grid;
    }
}
