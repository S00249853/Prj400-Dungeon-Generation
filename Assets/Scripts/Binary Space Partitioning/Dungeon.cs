
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.ProBuilder;
using Random = UnityEngine.Random;

public class Dungeon : MonoBehaviour
{
    public int dungeonWidth, dungeonLength, roomWidthMin, roomLengthMin, maxIterations, corridorWidth, stairsCount;
    [Range(0.0f, 0.3f)]
    public float roomBottomCornerModifier;
    [Range(0.7f, 1.0f)]
    public float roomTopCornerModifier;
    [Range(0, 2)]
    public int roomOffset;
    public GameObject wallVertical, wallHorizontal;
    public GameObject door, stairs;
    List<Vector3Int> possibleDoorVerticalPosition;
    List<Vector3Int> possibleDoorHorizontalPosition;
    List<Vector3Int> possibleWallHorizontalPosition;
    List<Vector3Int> possibleWallVerticalPosition;

    public List<GameObject> entryPrefabs;
    public List<GameObject> basicPrefabs;
    public List<GameObject> enemyPrefabs;
    public List<GameObject> treasurePrefabs;
    public List<GameObject> bossPrefabs;

    Dictionary<RoomType, List<GameObject>> roomFiller;

    public Material material;
    private void Start()
    {
        roomFiller = new Dictionary<RoomType, List<GameObject>> {
            {RoomType.Entry, entryPrefabs },
            {RoomType.Basic, basicPrefabs},
            {RoomType.Enemy, enemyPrefabs },
            {RoomType.Treasure, treasurePrefabs },
            {RoomType.Boss, bossPrefabs } };
        DungeonCreator();
    }
    public void DungeonCreator()
    {
        DestroyAllChildren();
        DungeonGenerator generator = new DungeonGenerator(dungeonWidth, dungeonLength);
        var listOfRooms = generator.CalculateDungeon(
            maxIterations,
            roomWidthMin,
            roomLengthMin,
            roomBottomCornerModifier,
            roomTopCornerModifier,
            roomOffset,
            corridorWidth,
            door,
            0,
            this.transform);
        this.transform.position = new Vector3(0, 10, 0);
        var listOfRooms2 = generator.CalculateDungeon(
            maxIterations, 
            roomWidthMin,
            roomLengthMin,
            roomBottomCornerModifier,
            roomTopCornerModifier,
            roomOffset,
            corridorWidth,
            door,
            10,
            this.transform);
        GameObject wallParent = new GameObject("WallParent");
        wallParent.transform.parent = transform;
        possibleDoorVerticalPosition = new List<Vector3Int>();
        possibleDoorHorizontalPosition = new List<Vector3Int>();
        possibleWallHorizontalPosition = new List<Vector3Int>();
        possibleWallVerticalPosition = new List<Vector3Int>();
        for (int i = 0; i < listOfRooms.Count; i++)
        {
            CreateMesh(listOfRooms[i].BottomLeftAreaCorner, listOfRooms[i].TopRightAreaCorner, 0, 0);
        }
        for (int i = 0; i < listOfRooms2.Count; i++)
        {
            CreateMesh(listOfRooms2[i].BottomLeftAreaCorner, listOfRooms2[i].TopRightAreaCorner, 10, 10);
        }
        CreateWalls(wallParent);
        List<RoomNode> rooms1 = listOfRooms.OfType<RoomNode>().ToList();
        List<RoomNode> rooms2 = listOfRooms2.OfType<RoomNode>().ToList();
        int noOfStairs = stairsCount;

        //foreach (RoomNode room1 in rooms1)
        //{
        //    foreach(RoomNode room2 in rooms2)
        //    {
        //        if (stairsCount > 0)
        //        {
        //            PlaceStairs(room1, room2);
        //        }
        //    }
        //}

        foreach (RoomNode node in rooms1)
        {
            FillRoom(node, 0.52f);
        }
        foreach (RoomNode node in rooms2)
        {
            FillRoom(node, 10.52f);
        }
    }
    public void FillRoom(RoomNode node, float height)
    {
        foreach (GameObject obj in roomFiller[node.roomType])
        {
            Vector3 pos = new Vector3(Random.Range(node.BottomLeftAreaCorner.x + .5f, node.TopRightAreaCorner.x - .5f), height, Random.Range(node.BottomLeftAreaCorner.y + 0.5f, node.TopRightAreaCorner.y - 0.5f));
            Instantiate(obj, pos, Quaternion.identity);
        }
    }

    //public void MakeStairsList(RoomNode bottom, RoomNode top)   Return to this later
    //{

    //}

    public void PlaceStairs(RoomNode bottom, RoomNode top)
    {
        Vector2Int point = StructureHelper.PointWithinTwoBounds(bottom.BottomLeftAreaCorner, bottom.TopRightAreaCorner, top.BottomLeftAreaCorner, top.TopRightAreaCorner, 15, 15);
        Vector2Int check = new Vector2Int(0, 0);

        if (point == check)
        {
            return;
        }
        else
        {
            Instantiate(stairs, new Vector3(point.x, 0, point.y), Quaternion.identity);
            stairsCount--;
        }
    }

    private void CreateWalls(GameObject wallParent)
    {
        foreach (var wallPosition in possibleWallHorizontalPosition)
        {
            CreateWall(wallParent, wallPosition, wallHorizontal);
        }
        foreach (var wallPosition in possibleWallVerticalPosition)
        {
            CreateWall(wallParent, wallPosition, wallVertical);
        }
    }

    private void CreateWall(GameObject wallParent, Vector3Int wallPosition, GameObject wallPrefab)
    {
        Instantiate(wallPrefab, wallPosition, Quaternion.identity, wallParent.transform);
    }

    private void CreateMesh(Vector2 bottomLeftCorner, Vector2 topRightCorner, float height1, float height2)
    {
        Vector3 BottomLeftCorner = new Vector3(bottomLeftCorner.x, height1, bottomLeftCorner.y);
        Vector3 BottomRightCorner = new Vector3(topRightCorner.x, height2, bottomLeftCorner.y);
        Vector3 TopLeftCorner = new Vector3(bottomLeftCorner.x, height1, topRightCorner.y);
        Vector3 TopRightCorner = new Vector3(topRightCorner.x, height2, topRightCorner.y);

        Vector3[] vertices = new Vector3[]
        {
            TopLeftCorner,
            TopRightCorner,
            BottomLeftCorner,
            BottomRightCorner
        };

        Vector2[] uvs = new Vector2[vertices.Length];
        for (int i = 0; i < uvs.Length; i++)
        {
            uvs[i] = new Vector2(vertices[i].x, vertices[i].z);
        }

        int[] triangles = new int[]
        {
            0,
            1,
            2,
            2,
            1,
            3
        };
        Mesh mesh = new Mesh();
        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        

        GameObject dungeonFloor = new GameObject("Mesh"+bottomLeftCorner, typeof(MeshFilter), typeof(MeshRenderer));

        dungeonFloor.transform.position = Vector3.zero;
        dungeonFloor.transform.localScale = Vector3.one;
        dungeonFloor.GetComponent<MeshFilter>().mesh = mesh;
        dungeonFloor.GetComponent<MeshRenderer>().material = material;
        dungeonFloor.GetComponent<MeshCollider>();
        dungeonFloor.transform.parent = transform;

        for (int row = (int)BottomLeftCorner.x; row < (int)BottomRightCorner.x; row++)
        {
            var wallPosition = new Vector3(row, height1, BottomLeftCorner.z);
            AddWallPositionToList(wallPosition, possibleWallHorizontalPosition, possibleDoorHorizontalPosition);
        }
        for (int row = (int)TopLeftCorner.x; row < (int)TopRightCorner.x; row++ )
        {
            var wallPosition = new Vector3(row, height1, TopRightCorner.z);
            AddWallPositionToList(wallPosition, possibleWallHorizontalPosition, possibleDoorHorizontalPosition);
        }    
        for(int col = (int)BottomLeftCorner.z; col < (int)TopLeftCorner.z; col++ )
        {
            var wallPosition = new Vector3(BottomLeftCorner.x, height1, col);
            AddWallPositionToList(wallPosition, possibleWallVerticalPosition, possibleDoorVerticalPosition);
        }
        for (int col = (int)BottomRightCorner.z; col < (int)TopRightCorner.z; col++)
        {
            var wallPosition = new Vector3(BottomRightCorner.x, height1, col);
            AddWallPositionToList(wallPosition, possibleWallVerticalPosition, possibleDoorVerticalPosition);
        }

    }

    private void AddWallPositionToList(Vector3 wallPosition, List<Vector3Int> wallList, List<Vector3Int> doorList)
    {
        Vector3Int point = Vector3Int.CeilToInt(wallPosition);
        if (wallList.Contains(point))
        {
            doorList.Add(point);
            wallList.Remove(point);
        }
        else
        {
            wallList.Add(point);
        }
    }

    public void DestroyAllChildren()
    {
        while(transform.childCount != 0)
        {
            foreach(Transform item in transform)
            {
                DestroyImmediate(item.gameObject);
            }
        }
    }
}
