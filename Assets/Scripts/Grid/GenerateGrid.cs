using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GenerateGrid", menuName = "Scriptable Objects/GenerateGrid")]
public class GenerateGrid : ScriptableObject
{
    [SerializeField] private int NumRows;
    [SerializeField] private int NumCols;
    [SerializeField] private Vector3 Origin;
    [SerializeField] private float SpacingDistance;

    private GameObject _gridPointPrefab;
    private GameObject _gridParentPrefab;
    private GameObject _gridParent;
    
    /// <summary>
    /// Create a grid of points in the scene based of the asset we are using in the GridMaker window.
    /// </summary>
    public void GenerateNewGrid()
    {
        if(_gridParent != null)
        {
            ClearGrid();
        }
        _gridPointPrefab = Resources.Load<GameObject>("GridPoint");
        _gridParentPrefab = Resources.Load<GameObject>("GridParent");
        if(_gridPointPrefab == null)
        {
            Debug.Log("Could not find Grid Point Prefab");
            return;
        }

        Debug.Log("Grid Point Prefab Found!");
        _gridParent = Instantiate(_gridParentPrefab, Origin, Quaternion.identity);
        for (int y = 0; y < NumRows; y++)
        {
            for(int x = 0; x < NumCols; x++)
            {
                Vector3 newPos = Origin + new Vector3(x * SpacingDistance, 0, y * SpacingDistance);
                GameObject point = Instantiate(_gridPointPrefab, newPos, Quaternion.identity, _gridParent.transform);
                point.name = $"Grid Point ({x}, {y})";
            }
        }

    }

    private void ClearGrid()
    {
        SmartDestroy(_gridParent);
    }

    /// <summary>
    /// Destroy a single grid object in the scene 
    /// </summary>
    /// <param name="obj"></param>
    public static void SmartDestroy(UnityEngine.Object obj)
    {
        if (obj == null)
        {
            return;
        }

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            GameObject.DestroyImmediate(obj);
        }
#endif

    }

    public Tuple<int, int> GetGridDimension()
    {
        return new Tuple<int, int>(NumRows, NumCols);
    }

}
