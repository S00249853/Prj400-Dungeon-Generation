using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class WaveFunctionCollapse1stAttempt : MonoBehaviour
{

    public List<TileNode> baseTiles;
    public Tilemap tilemap;

    public int height;
    public int width;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        WFC();
    }

    void WFC()
    {
        List<TileNode> tiles = new List<TileNode>();
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                List<TileNode> validTiles = FindValidTiles(tiles, new Vector2(i, j));
                TileNode tile = ReturnRandomTile(validTiles);
                tile.x = i;
                tile.y = j;
                tiles.Add(tile);
            }
        }
        foreach (TileNode tile in tiles)
        {
            tilemap.SetTile(new Vector3Int(tile.x, tile.y), tile.baseTile);
        }
    }

    TileNode ReturnRandomTile(List<TileNode> tiles)
    {
        return tiles[Random.Range(0, tiles.Count - 1)];
    }

    List<TileNode> FindValidTiles(List<TileNode> currentTiles, Vector2 pos)
    {
        if (currentTiles.Count == 0)
        {
            return baseTiles;
        }
        else 
        {
            TileNode below = null;
            TileNode left = null;
            foreach (TileNode node in currentTiles)
            {
                if (node.x == pos.x && node.y == pos.y - 1)
                {
                    below = node;
                }
                if (node.x == pos.x - 1 && node.y == pos.y)
                {
                    left = node;
                }
            }

            if (below != null && left == null)
            {
                return below.up;
            }
            else if (below == null && left != null)
            {
                return left.right;
            }
            else if (below != null && left != null)
            {
                List<TileNode> valid = new List<TileNode>();
                foreach (TileNode node1 in below.up)
                {
                    foreach (TileNode node2 in left.right)
                    {
                        if (node1 == node2)
                        {
                            valid.Add(node1);
                        }
                    }
                }
                return valid;
            }
            else
            {
                return baseTiles;
            }
        }
     
    }
}
