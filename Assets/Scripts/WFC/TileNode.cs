using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileNode : MonoBehaviour
{
    public Tile baseTile;

    public List<TileNode> right;
    public List<TileNode> left;
    public List<TileNode> up;
    public List<TileNode> down;

    public int x;
    public int y;
}
