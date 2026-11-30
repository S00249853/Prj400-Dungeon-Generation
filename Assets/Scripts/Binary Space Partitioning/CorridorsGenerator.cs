using System;
using System.Collections.Generic;
using System.Linq;

public class CorridorsGenerator
{
    public List<Node> CreateCorridor(List<RoomNode> allNodesCollection, int corridorWidth)
    {
        List<Node> corridors = new List<Node>();
        Queue<RoomNode> roomsToCheck = 
            new Queue<RoomNode>(allNodesCollection.OrderByDescending(node => node.TreeLayerIndex).ToList());
    while(roomsToCheck.Count > 0)
        {
            var node = roomsToCheck.Dequeue();
            if (node.Children.Count == 0)
            {
                continue;
            }
            CorridorNode corridor = new CorridorNode(node.Children[0], node.Children[1], corridorWidth);
            corridors.Add(corridor);
        }
    return corridors;
    }
}