using System;
using System.Collections.Generic;
using UnityEngine;
public class PathfindingBehavior : MonoBehaviour
{
    public LineRenderer Line;
    


    public void UpdateLine(List<Transform> path)
    {
        if(path == null)
        {
            Line.positionCount = 0;
            return;
        }
        Line.positionCount = path.Count;
        for (int i = 0; i < path.Count; i++)
        {
            Line.SetPosition(i, path[i].position);
        }
    }
    public List<Transform> FindAStarPath(CellStats start, CellStats end, bool turnAround = false)
    {
        if(start == end)
        {
            return new();
        }
        
        // Initialize both open and closed list
        List<Transform> answer = new();
        List<CellStats> openList = new();
        List<CellStats> closedList = new();


        openList.Add(start); // Add the start node


        //add cell behind to closed set  
        /*Tuple<int, int> currentCoordinates = start.GetCellCoords();
        Tuple<int, int> behindDirection = new Tuple<int, int>(currentMovementDirection.Item2 * -1, currentMovementDirection.Item1 * -1);
        Tuple<int, int> behindCoordinates = EntityGrid.Instance.AddCoords(currentCoordinates, behindDirection);*/

        CellStats currentNode = null;

        // Loop until you find the end
        while (openList.Count > 0)
        {
            openList.Sort(Comparer<CellStats>.Create((s1, s2) => s1.F.CompareTo(s2.F))); //let the currentNode equal the node with the least f value
            currentNode = openList[0];
            openList.RemoveAt(0);
            closedList.Add(currentNode);//add the current node to the closed list

            //if the current node is the end goal, add each node to the answer list by iterating through the parents of each node
            if (currentNode == end)
            {
                while (currentNode != start)
                {
                    answer.Add(currentNode.gameObject.transform);
                    currentNode = currentNode.parent;
                }
                answer.Reverse();
                return answer;
            }


            List<CellStats> neighbors = new();
            neighbors = EntityGrid.Instance.GetNeighborsOfCell(currentNode);


            foreach (CellStats neighbor in neighbors)
            {
                if (!EntityGrid.Instance.IsSailableForShip(neighbor.GetCellCoords()) || closedList.Contains(neighbor))
                {
                    continue;
                }

                float cost = currentNode.G + HeuristicCostEstimate(currentNode, neighbor);
                if (cost < neighbor.G || !openList.Contains(neighbor))
                {
                    neighbor.G = cost;
                    neighbor.H = HeuristicCostEstimate(neighbor, end);
                    neighbor.parent = currentNode;
                    if (!openList.Contains(neighbor))
                    {
                        openList.Add(neighbor);
                    }
                }

            }
            neighbors.Clear();
        }


        return null;
    }


    private float HeuristicCostEstimate(CellStats cell1, CellStats cell2)
    {
        Tuple<int, int> cellOneCoords = cell1.GetCellCoords();
        Tuple<int, int> cellTwoCoords = cell2.GetCellCoords();

        return Mathf.Sqrt(Mathf.Pow((cellTwoCoords.Item1 - cellOneCoords.Item1), 2) + Mathf.Pow((cellTwoCoords.Item2 - cellOneCoords.Item2), 2));

    }

}
