using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Singleton Grid that the player and enemies move on
/// </summary>
public class EntityGrid : MonoBehaviour
{
    [SerializeField] private Transform GridPointParent;
    [SerializeField] private GenerateGrid GridGenerator;
    public static EntityGrid Instance;
    public CellStats[,] cellGrid;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }

        else
        {
            Destroy(this.gameObject);
        }

        //Get the dimensions of the grid and intialize the 2D array of CellStats to the grids in the scene
        Tuple<int, int> gridDimensions = GridGenerator.GetGridDimension();

        /*
         * TO DO:
         * Figure out the weird discrepencies I have differentiating between rows and columns In creating this cell grid array, and refix every other issue I have with this
         * row column nonsense, such as in GetCellStats and IsValidCoordinate
         */
        cellGrid = new CellStats[gridDimensions.Item1, gridDimensions.Item2];
        int i = 0;
        for(int y = 0; y < cellGrid.GetLength(0); y++)
        {
            for(int x = 0; x < cellGrid.GetLength(1); x++)
            {
                cellGrid[y, x] = GridPointParent.GetChild(i).GetComponent<CellStats>();
                i++;
            }
        }

    }

    private void Start()
    {
        
    }

    public bool IsValidCoordinate(int rowCoord, int colCoord)
    {
        return (rowCoord >= 0 && rowCoord < cellGrid.GetLength(1)) && (colCoord >= 0 && colCoord < cellGrid.GetLength(0));
    }

    public bool IsSailableForShip(Tuple<int, int> coords)
    {
        if(!IsValidCoordinate(coords.Item1, coords.Item2))
        {
            return false;
        }
        //Debug.Log($"Proposed Coords: {coords.Item1}, {coords.Item2}. Gameobject: {GetCellStats(coords.Item1, coords.Item2).gameObject.name}");
        return GetCellStats(coords.Item1, coords.Item2).ShipCanSailHere;
    }

    public CellStats GetCellStats(int rowPosition, int colPosition)
    {
        if(!IsValidCoordinate(rowPosition, colPosition))
        {
            return null;
        }
        
        return cellGrid[colPosition, rowPosition];
    }

    public Tuple<int, int> AddCoords(Tuple<int, int> firstCoord, Tuple<int, int> secondCoord)
    {
        return new Tuple<int, int>(firstCoord.Item1 + secondCoord.Item1, firstCoord.Item2 + secondCoord.Item2);
    }

    public List<CellStats> GetNeighborsOfCell(CellStats cell)
    {
        Tuple<int, int> coordinatesOfCell = cell.GetCellCoords();
        if (!IsValidCoordinate(coordinatesOfCell.Item1, coordinatesOfCell.Item2))
        {
            Debug.Log($"cell is not a valid coordinate: {coordinatesOfCell.Item1}, {coordinatesOfCell.Item2}");
            return null;
        }

        List<CellStats> answer = new();
        HashSet<Tuple<int, int>> dxdySet = new HashSet<Tuple<int, int>>{    new Tuple<int, int>(0,1),
                                                                            new Tuple<int, int>(0,-1),
                                                                            new Tuple<int, int>(1,0),
                                                                            new Tuple<int, int>(-1,0)};

        /*Tuple<int, int> backwardsMoveDirection = new Tuple<int, int>(-1 * currentMoveDirection.Item1, -1 * currentMoveDirection.Item2);

        //Debug.Log(backwardsMoveDirection);
        if (dxdySet.Contains(backwardsMoveDirection))
        {
            dxdySet.Remove(backwardsMoveDirection);
        }*/
        string debugStatement = "";
        foreach (Tuple<int, int> dxdyCoord in dxdySet)
        {
            Tuple<int, int> prospectiveCoordinate = AddCoords(dxdyCoord, coordinatesOfCell);
            if (IsValidCoordinate(prospectiveCoordinate.Item1, prospectiveCoordinate.Item2))
            {
                answer.Add(GetCellStats(prospectiveCoordinate.Item1, prospectiveCoordinate.Item2));
                debugStatement += $"{prospectiveCoordinate.Item1}, {prospectiveCoordinate.Item2}";
            }

            else
            {
                //Debug.Log($"{prospectiveCoordinate.Item1}, {prospectiveCoordinate.Item2}");
            }
        }


        if (cell.exitCell != null)
        {
            answer.Add(cell.exitCell);
        }

        //Debug.Log(debugStatement);
        return answer;
    }


}
