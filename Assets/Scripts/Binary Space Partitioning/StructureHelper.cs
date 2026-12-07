using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public static class StructureHelper
{
    public static List<Node> TraverseGraphToExtractLowestLeafs(Node parentNode)
    {
        Queue<Node> nodesToCheck = new Queue<Node>();
        List<Node> listToReturn = new List<Node>();
        if(parentNode.Children.Count == 0)
        {
            return new List<Node>() { parentNode };
        }
        foreach (var child in parentNode.Children)
        {
            nodesToCheck.Enqueue(child);
        }
        while (nodesToCheck.Count > 0) 
        {
            var currentNode = nodesToCheck.Dequeue();
            if(currentNode.Children.Count == 0)
            {
                listToReturn.Add(currentNode);
            }
            else
            {
                foreach(var child in currentNode.Children)
                {
                    nodesToCheck.Enqueue(child);
                }
            }
        }
        return listToReturn;
    }

    public static Vector2Int GenerateBottomLeftCornerBetween(Vector2Int boundaryLeftPoint, Vector2Int boundaryRightPoint, float pointModifier, int offset)
    {
        int xMin = boundaryLeftPoint.x + offset;
        int xMax = boundaryRightPoint.x - offset;
        int yMin = boundaryLeftPoint.y + offset;
        int yMax = boundaryRightPoint.y - offset;
        return new Vector2Int(Random.Range(xMin, (int)(xMin + (xMax - xMin) * pointModifier)),
            Random.Range(yMin, (int)(yMin + (yMax - yMin) * pointModifier)));
    }

    public static Vector2Int GenerateTopRightCornerBetween(Vector2Int boundaryLeftPoint, Vector2Int boundaryRightPoint, float pointModifier, int offset)
    {
        int xMin = boundaryLeftPoint.x + offset;
        int xMax = boundaryRightPoint.x - offset;
        int yMin = boundaryLeftPoint.y + offset;
        int yMax = boundaryRightPoint.y - offset;
        return new Vector2Int(Random.Range((int)(xMin + (xMax-xMin) * pointModifier),xMax),
            Random.Range((int)(yMin + (yMax - yMin) * pointModifier),yMax));
    }

    public static Vector2Int CalculateMiddlePoint(Vector2Int v1, Vector2Int v2)
    {
        Vector2 sum = v1 + v2;
        Vector2 tempVector = sum / 2;
        return new Vector2Int((int)tempVector.x, (int)tempVector.y);
    }

    public static Vector2Int PointWithinTwoBounds(Vector2Int lowBottomLeft, Vector2Int lowTopRight, Vector2Int highBottomLeft, Vector2Int highTopRight, int width, int length)
    {
        //Checks if the two bounds do not overlap
        if (highBottomLeft.y >= lowTopRight.y || highTopRight.y <= lowBottomLeft.y)
        {
            return new Vector2Int(0, 0);
        }
        //Checks if the lower bounds is within the higher bounds, and is big enough
        else if(lowBottomLeft.x >= highBottomLeft.x && lowBottomLeft.y >= highBottomLeft.y && lowTopRight.x <= highTopRight.x && lowTopRight.y <= highTopRight.y && lowTopRight.x - lowBottomLeft.x >= width && lowTopRight.y - lowBottomLeft.y >= length)  
        {
            return new Vector2Int((lowBottomLeft.x + lowTopRight.x) / 2, (lowBottomLeft.y + lowTopRight.y) / 2);
        }
        //Checks if the higher bounds is within the lower bounds, and is big enough
        else if (lowBottomLeft.x <= highBottomLeft.x && lowBottomLeft.y <= highBottomLeft.y && lowTopRight.x >= highTopRight.x && lowTopRight.y >= highTopRight.y && highTopRight.x - highBottomLeft.x >= width && highTopRight.y - highBottomLeft.y >= length)
        {
            return new Vector2Int((highBottomLeft.x + highTopRight.x) / 2, (highBottomLeft.y + highTopRight.y) / 2);
        }
        //Checks if the bottom left of the higher bounds is within the lower bounds, and if the top right of the lower bounds is within the higher bounds, and if it is big enough
        else if (lowBottomLeft.x <= highBottomLeft.x && lowBottomLeft.y <= highBottomLeft.y && lowTopRight.x <= highTopRight.x && lowTopRight.y <= highTopRight.y && lowTopRight.x - highBottomLeft.x >= width && lowTopRight.y - highBottomLeft.y >= length)
        {
            return new Vector2Int((highBottomLeft.x + lowTopRight.x) / 2, (highBottomLeft.y + lowTopRight.y) / 2);
        }
        //Checks if the bottom left of the lower bounds is within the higher bounds, and if the top right of the higher bounds is within the lower bounds, and if it is big enough
        else if (lowBottomLeft.x >= highBottomLeft.x && lowBottomLeft.y >= highBottomLeft.y && lowTopRight.x >= highTopRight.x && lowTopRight.y >= highTopRight.y && highTopRight.x - lowBottomLeft.x >= width && highTopRight.y - lowBottomLeft.y >= length)
        {
            return new Vector2Int((lowBottomLeft.x + highTopRight.x) / 2, (lowBottomLeft.y + highTopRight.y) / 2);
        }
        else
        {
            return new Vector2Int(0, 0);
        }
    }
}