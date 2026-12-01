using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class DungeonGenerator : MonoBehaviour 
{
    List<RoomNode> allNodesCollection = new List<RoomNode>();
    private int dungeonWidth;
    private int dungeonLength;

    public DungeonGenerator(int dungeonWidth, int dungeonLength)
    {
        this.dungeonWidth = dungeonWidth;
        this.dungeonLength = dungeonLength;
    }

    public List<Node> CalculateDungeon(int maxIterations, int roomWidthMin, int roomLengthMin, float roomBottomCornerModifier, float roomTopCornerModifier, int roomOffset, int corridorWidth, GameObject door, float height, Transform transform)
    {
        BinarySpacePartitioner bsp = new BinarySpacePartitioner(dungeonWidth, dungeonLength);
        allNodesCollection = bsp.PrepareNodesCollection(maxIterations, roomWidthMin, roomLengthMin);
        List<Node> roomSpaces = StructureHelper.TraverseGraphToExtractLowestLeafs(bsp.RootNode);
        
        RoomGenerator roomGenerator = new RoomGenerator(maxIterations, roomWidthMin, roomLengthMin);
        List<RoomNode> roomList = roomGenerator.GenerateRoomsInGivenSpaces(roomSpaces, roomBottomCornerModifier,  roomTopCornerModifier,  roomOffset);

        CorridorsGenerator corridorGenerator = new CorridorsGenerator();
        var corridorList = corridorGenerator.CreateCorridor(allNodesCollection, corridorWidth);

        foreach (CorridorNode corridor in corridorList)
        {
            if (corridor.orientation == Orientation.Horizontal)
            {
              GameObject newDoor = Instantiate(door, new Vector3((corridor.BottomLeftAreaCorner.x + corridor.TopRightAreaCorner.x) / 2, height, (corridor.BottomLeftAreaCorner.y + corridor.TopRightAreaCorner.y) / 2), Quaternion.identity);
                newDoor.transform.localScale = new Vector3(newDoor.transform.localScale.x, newDoor.transform.localScale.y, corridorWidth);
                newDoor.transform.parent = transform;
            }
            else
            {
                GameObject newDoor = Instantiate(door, new Vector3((corridor.BottomLeftAreaCorner.x + corridor.TopRightAreaCorner.x) / 2, height, (corridor.BottomLeftAreaCorner.y + corridor.TopRightAreaCorner.y) / 2), Quaternion.identity);
                newDoor.transform.localScale = new Vector3(corridorWidth, newDoor.transform.localScale.y, newDoor.transform.localScale.z);
                newDoor.transform.parent = transform;
            }
        }
        
        return new List<Node>(roomList).Concat(corridorList).ToList();
    }
}