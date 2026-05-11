using System.Collections.Generic;
using System.Linq;

public class Cell
{
    public List<TilePrototype> PossibleTiles { get; set; }
    public TilePrototype CollapsedTile { get; private set; }
    public bool IsCollapsed => CollapsedTile != null;

    public Cell(List<TilePrototype> allTiles)
    {
        PossibleTiles = new List<TilePrototype>(allTiles);
    }

    public int GetEntropy()
    {
        return PossibleTiles.Count;
    }

    public void Collapse(System.Random random)
    {
        if (PossibleTiles.Count == 0)
            return;

        float totalWeight = PossibleTiles.Sum(t => t.weight);
        float randomValue = (float)random.NextDouble() * totalWeight;
        float cumulative = 0;

        foreach (TilePrototype tile in PossibleTiles)
        {
            cumulative += tile.weight;
            if (randomValue <= cumulative)
            {
                CollapsedTile = tile;
                PossibleTiles = new List<TilePrototype> { tile };
                return;
            }
        }

        CollapsedTile = PossibleTiles[random.Next(PossibleTiles.Count)];
        PossibleTiles = new List<TilePrototype> { CollapsedTile };
    }
}